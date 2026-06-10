using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Services.SignalrConnection
{
    public class SignalrServiceImpl
    {
        private HubConnection _connection;
        private readonly ILogger<SignalrServiceImpl> _logger;
        public SignalrServiceImpl(ILogger<SignalrServiceImpl> logger)
        {
            _logger = logger;
        }

        private async Task ConnectToServerAsync()
        {
            // 构建连接
            _connection = new HubConnectionBuilder()
                .WithUrl("http://yourserver.com/signalr") // 替换为你的服务器地址
                .ConfigureLogging(logging => logging.SetMinimumLevel(LogLevel.Information))
                .Build();

            // 处理从服务端接收到的消息
            _connection.On<string>("ReceiveMessage", (message) =>
            {
                Console.WriteLine(message);
                // 在这里更新UI，例如将消息添加到文本框
            });

            try
            {
                // 启动连接
                await _connection.StartAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }
    }
}
