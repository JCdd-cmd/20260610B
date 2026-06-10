using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestSharp.Authenticators;
using RestSharp;

namespace LTN.CS.Base.Extensions
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Base.Extensions/RestSharpClient 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/3 15:44:48
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/3 15:44:48
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class RestSharpClient
    {
        private RestClient _client;

        private string BaseUrl { get; set; }
        private Uri _BaseUrl { get; set; }

        private string DefaultDateParameterFormat { get; set; }

        private IAuthenticator DefaultAuthenticator { get; set; }

        public RestSharpClient(string baseUrl, IAuthenticator authenticator = null)
        {
            BaseUrl = baseUrl;
            DefaultAuthenticator = authenticator;
            DefaultDateParameterFormat = "yyyy-MM-dd HH:mm:ss";

            RestClientOptions options = new RestClientOptions(BaseUrl);

            DefaultAuthenticator = authenticator;

            _client = new RestClient(options);
            //默认校验器
            if (DefaultAuthenticator != null)
            {
                options.Authenticator = DefaultAuthenticator;
                //_client.Authenticator = DefaultAuthenticator;
            }

        }

        public RestSharpClient(Uri baseUrl, IAuthenticator authenticator = null)
        {
            _BaseUrl = baseUrl;
            DefaultAuthenticator = authenticator;
            DefaultDateParameterFormat = "yyyy-MM-dd HH:mm:ss";

            RestClientOptions options = new RestClientOptions(_BaseUrl);
            DefaultAuthenticator = authenticator;

            _client = new RestClient(options);
            //默认校验器
            if (DefaultAuthenticator != null)
            {
                options.Authenticator = DefaultAuthenticator;

                //_client.Authenticator = DefaultAuthenticator;
            }

        }

        public RestResponse Execute(RestRequest request)
        {
            //request.DateFormat = string.IsNullOrEmpty(request.DateFormat) ? DefaultDateParameterFormat : request.DateFormat;
            var response1 = _client.ExecuteAsync(request).Result;
            return response1;
        }


        public async Task<RestResponse> ExecuteAsync(RestRequest request)
        {
            var response1 = await _client.ExecuteAsync(request);
            return response1;
        }
        //public T Execute<T>(RestRequest request) where T : new()
        //{
        //    request.RequestFormat = string.IsNullOrEmpty(request.RequestFormat) ? DefaultDateParameterFormat : request.RequestFormat;
        //    var response = _client.Execute<T>(request);
        //    return response.Data;
        //}

        //public RestRequestAsyncHandle ExecuteAsync(RestRequest request, Action<RestRequest> callback)
        //{
        //    request.DateFormat = string.IsNullOrEmpty(request.DateFormat) ? DefaultDateParameterFormat : request.DateFormat;
        //    return _client.ExecuteAsync(request, callback);
        //}

        //public RestRequestAsyncHandle ExecuteAsync<T>(IRestRequest request, Action<IRestResponse<T>> callback) where T : new()
        //{
        //    request.DateFormat = string.IsNullOrEmpty(request.DateFormat) ? DefaultDateParameterFormat : request.DateFormat;
        //    return _client.ExecuteAsync<T>(request, callback);
        //}
    }
}
