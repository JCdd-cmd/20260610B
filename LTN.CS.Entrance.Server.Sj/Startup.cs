using Autofac;
using Autofac.Core;
using Autofac.Extensions.DependencyInjection;
using LTN.CS.Base;
using LTN.CS.Base.Factory;
using LTN.CS.Entrance.Server.Base.HostedServices;
using LTN.CS.Entrance.Server.Base.Hubs;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Configuration;
using System.Reflection;

namespace LTN.CS.Entrance.Server.Zb
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }
        public IServiceCollection serviceDescriptors { get; set; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddAutofac();

            services.AddRouting();

            services.AddSingleton(App.Configuration);
             services.AddHostedService<ClientsSendMessageHostedService>();
             services.AddHostedService<ClientsSendCameraPhotoHostedService>();
             services.AddHostedService<ClientsSendHeatNoStatusInfoHostedService>();
            services.AddSignalR();

            services.Configure<FormOptions>(x =>
            {
                x.ValueLengthLimit = int.MaxValue;
                x.MultipartBodyLengthLimit = int.MaxValue;
                x.MemoryBufferThreshold = int.MaxValue;
            });
            services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
                options.KnownNetworks.Clear();
                options.KnownProxies.Clear();
            });
            services.AddControllers()
               .AddNewtonsoftJson(
                   options =>
                   {
                       options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
                       options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Local;  // 设置时区为 UTC)
                       options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss.fff";
                   }

               ).ConfigureApiBehaviorOptions(options =>
               {
                   options.SuppressModelStateInvalidFilter = true;  //抑制系统自带模型验证

               });
            services.AddEndpointsApiExplorer();
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddMemoryCache();
            services.Configure<FormOptions>(x =>
            {
                x.ValueLengthLimit = int.MaxValue;
                x.MultipartBodyLengthLimit = int.MaxValue; // In case of multipart
            });
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("BM", new OpenApiInfo
                {
                    Title = "公共模块",
                    Version = "v1",
                });
                //设置要展示的接口
                c.DocInclusionPredicate((docName, apiDes) =>
                {
                    if (!apiDes.TryGetMethodInfo(out MethodInfo method))
                        return false;
                    /*使用ApiExplorerSettingsAttribute里面的GroupName进行特性标识
                     * DeclaringType只能获取controller上的特性
                     * 我们这里是想以action的特性为主
                     * */
                    var version = method.DeclaringType.GetCustomAttributes(true).OfType<ApiExplorerSettingsAttribute>().Select(m => m.GroupName);
                    if (docName == "v1" && !version.Any())
                        return true;
                    //这里获取action的特性
                    var actionVersion = method.GetCustomAttributes(true).OfType<ApiExplorerSettingsAttribute>().Select(m => m.GroupName);
                    if (actionVersion.Any())
                        return actionVersion.Any(v => v == docName);
                    return version.Any(v => v == docName);
                });

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                    c.IncludeXmlComments(xmlPath, true);
            });
            serviceDescriptors = services;
        }



        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app)
        {
            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
            });
            app.UseRouting();
            var virtualPath = App.Configuration.GetValue<string>("AppSettings:VirtualPath");
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint($"{virtualPath}swagger/BM/swagger.json", "公共模块");
                c.RoutePrefix = "swagger";
                c.DocExpansion(DocExpansion.None);
            });
            app.UseSwagger(); // 可选，启用 swagger.json 端点
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapHub<NotificationsHub>("/notifications");
            }
            );
        }
    }
}
