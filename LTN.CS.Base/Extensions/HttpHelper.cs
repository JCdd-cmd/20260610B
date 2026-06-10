using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using LTN.CS.Tools.Extensions;
using Microsoft.VisualBasic;
using Newtonsoft.Json.Linq;
using RestSharp;
using RestSharp.Authenticators;

namespace LTN.CS.Base.Extensions
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Base.Extensions/HttpHelper 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/3 15:40:32
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/3 15:40:32
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class HttpHelper
    {
        public static string GetApi(string url, object body)
        {
            Uri uri = new Uri(url);
            var client = new RestSharpClient(uri);
            RestRequest request = new RestRequest(uri, Method.Get);
            request.RequestFormat = DataFormat.Json;
            if (body != null)
            {
                request.AddBody(body);
            }
            request.Timeout = TimeSpan.FromSeconds(10);
            var reponse = client.Execute(request);
            if (reponse.StatusCode != HttpStatusCode.OK)
            {
                throw new HttpRequestException($"Unexpected response, status code: {reponse.StatusCode}, error message: {reponse.ErrorMessage} .", reponse.ErrorException);
            }
            return reponse.Content;
        }

        public static MemoryStream FetchImageAsStream(string imageUrl)
        {
            Uri uri = new Uri(imageUrl);
            var client = new RestSharpClient(uri);
            RestRequest request = new RestRequest(uri, Method.Get);
            request.Timeout = TimeSpan.FromSeconds(10);
            // 发送请求并获取响应
            var reponse = client.Execute(request);
            if (reponse.StatusCode != HttpStatusCode.OK)
            {
                throw new HttpRequestException($"Unexpected response, status code: {reponse.StatusCode}, error message: {reponse.ErrorMessage} .", reponse.ErrorException);
            }
            return new MemoryStream(reponse.RawBytes);
        }

        public static T GetApi<T>(string url, string token, string operation, params KeyValuePair<string, string>[] nameValues)
        {
            var client = string.IsNullOrWhiteSpace(token) ? new RestSharpClient($"{url}") : new RestSharpClient($"{url}", new JwtAuthenticator(token));
            RestRequest request = new RestRequest(operation, Method.Get);
            request.Timeout = TimeSpan.FromSeconds(10);
            if (nameValues != null)
            {
                foreach (KeyValuePair<string, string> nameValue in nameValues)
                {
                    request.AddQueryParameter(nameValue.Key, nameValue.Value);
                }
            }

            var reponse = client.Execute(request);
            if (reponse.StatusCode != HttpStatusCode.OK)
            {
                throw new HttpRequestException($"Unexpected response, status code: {reponse.StatusCode}, error message: {reponse.ErrorMessage} .Content :{reponse.Content}", reponse.ErrorException);
            }

            var result = JsonSerializerExtensions.DeserializeObject<T>(reponse.Content);
            return result;
        }

        public static T GetApi<T>(string url, string token, string operation, object body)
        {
            var client = string.IsNullOrWhiteSpace(token) ? new RestSharpClient($"{url}") : new RestSharpClient($"{url}", new JwtAuthenticator(token));
            RestRequest request = new RestRequest(operation, Method.Get);
            //request.Timeout = 5000;
            request.RequestFormat = DataFormat.Json;
            request.AddBody(body);
            var reponse = client.Execute(request);
            if (reponse.StatusCode != HttpStatusCode.OK)
            {
                throw new HttpRequestException($"Unexpected response, status code: {reponse.StatusCode}, error message: {reponse.ErrorMessage} .", reponse.ErrorException);
            }

            var result = JsonSerializerExtensions.DeserializeObject<T>(reponse.Content);
            return result;
        }

        public static string PostApi(string url, Dictionary<string, string> nameValues)
        {
            Uri uri = new Uri(url);
            var client = new RestSharpClient(uri);
            RestRequest request = new RestRequest(uri, Method.Post);
            request.Timeout = TimeSpan.FromSeconds(10);
            if (nameValues != null)
            {
                foreach (KeyValuePair<string, string> nameValue in nameValues)
                {
                    request.AddParameter(nameValue.Key, nameValue.Value, ParameterType.QueryString);
                }
            }

            var reponse = client.Execute(request);
            if (reponse.StatusCode != HttpStatusCode.OK)
            {
                throw new HttpRequestException($"Unexpected response, status code: {reponse.StatusCode}, error message: {reponse.ErrorMessage} .", reponse.ErrorException);
            }
            return reponse.Content;
        }

        public static string PostApi(string url, object body)
        {
            Uri uri = new Uri(url);
            var client = new RestSharpClient(uri);
            RestRequest request = new RestRequest(uri, Method.Post);
            request.AddHeader("Accept", "application/json");
            request.RequestFormat = DataFormat.Json;
            request.Timeout = TimeSpan.FromSeconds(10);
            if (body != null)
            {
                request.AddParameter("application/json", JsonSerializerExtensions.SerializeObject(body), ParameterType.RequestBody);
            }
            var reponse = client.Execute(request);
            if (reponse.StatusCode != HttpStatusCode.OK)
            {
                throw new HttpRequestException($"Unexpected response, status code: {reponse.StatusCode}, error message: {reponse.ErrorMessage} .", reponse.ErrorException);
            }
            return reponse.Content;
        }

        public static T PostApi<T>(string url, string token, string operation, params KeyValuePair<string, string>[] nameValues)
        {
            var client = string.IsNullOrWhiteSpace(token) ? new RestSharpClient($"{url}") : new RestSharpClient($"{url}", new JwtAuthenticator(token));
            RestRequest request = new RestRequest(operation, Method.Post);
            //request.Timeout = 5000;
            if (nameValues != null)
            {
                foreach (KeyValuePair<string, string> nameValue in nameValues)
                {
                    request.AddParameter(nameValue.Key, nameValue.Value, ParameterType.QueryString);
                }
            }

            var reponse = client.Execute(request);
            if (reponse.StatusCode != HttpStatusCode.OK)
            {
                throw new HttpRequestException($"Unexpected response, status code: {reponse.StatusCode}, error message: {reponse.ErrorMessage} .", reponse.ErrorException);
            }

            var result = JsonSerializerExtensions.DeserializeObject<T>(reponse.Content);
            return result;
        }

        public static async Task<T> PostApiAsync<T>(string url, string token, string operation, params KeyValuePair<string, string>[] nameValues)
        {
            var client = string.IsNullOrWhiteSpace(token) ? new RestSharpClient($"{url}") : new RestSharpClient($"{url}", new JwtAuthenticator(token));
            RestRequest request = new RestRequest(operation, Method.Post);
            //request.Timeout = 5000;
            if (nameValues != null)
            {
                foreach (KeyValuePair<string, string> nameValue in nameValues)
                {
                    request.AddParameter(nameValue.Key, nameValue.Value, ParameterType.QueryString);
                }
            }

            var reponse = await client.ExecuteAsync(request);
            if (reponse.StatusCode != HttpStatusCode.OK)
            {
                throw new HttpRequestException($"Unexpected response, status code: {reponse.StatusCode}, error message: {reponse.ErrorMessage} .", reponse.ErrorException);
            }

            var result = JsonSerializerExtensions.DeserializeObject<T>(reponse.Content);
            return result;
        }

        public static T PostApi<T>(string url, string token, string operation, object body)
        {
            var client = string.IsNullOrWhiteSpace(token) ? new RestSharpClient($"{url}") : new RestSharpClient($"{url}", new JwtAuthenticator(token));
            RestRequest request = new RestRequest(operation, Method.Post);
            request.AddHeader("Accept", "application/json");
            request.RequestFormat = DataFormat.Json;
            //request.AddBody(body);
            request.AddParameter("application/json", JsonSerializerExtensions.SerializeObject(body), ParameterType.RequestBody);
            var reponse = client.Execute(request);
            if (reponse.StatusCode != HttpStatusCode.OK)
            {
                throw new HttpRequestException($"Unexpected response, status code: {reponse.StatusCode}, error message: {reponse.ErrorMessage} .", reponse.ErrorException);
            }

            var result = JsonSerializerExtensions.DeserializeObject<T>(reponse.Content);
            return result;
        }

        public static async Task<T> PostApi2Async<T>(string url, string token, string operation, object body)
        {
            var client = string.IsNullOrWhiteSpace(token) ? new RestSharpClient($"{url}") : new RestSharpClient($"{url}", new JwtAuthenticator(token));
            RestRequest request = new RestRequest(operation, Method.Post);
            request.Timeout = TimeSpan.FromSeconds(5);
            request.AddHeader("Accept", "application/json");
            request.RequestFormat = DataFormat.Json;
            request.AddBody(body);
            var reponse = await client.ExecuteAsync(request);
            if (reponse.StatusCode != HttpStatusCode.OK)
            {
                throw new HttpRequestException($"Unexpected response, status code: {reponse.StatusCode}, error message: {reponse.ErrorMessage} .", reponse.ErrorException);
            }

            var result = JsonSerializerExtensions.DeserializeObject<T>(reponse.Content);
            return result;
        }

        public static async Task<T> PostApiAsync<T>(string url, string token, string operation, object body)
        {
            var client = string.IsNullOrWhiteSpace(token) ? new RestSharpClient($"{url}") : new RestSharpClient($"{url}", new JwtAuthenticator(token));
            RestRequest request = new RestRequest(operation, Method.Post);
            request.Timeout = TimeSpan.FromSeconds(7);
            request.AddHeader("Accept", "application/json");
            request.RequestFormat = DataFormat.Json;
            //request.AddBody(body);
            request.AddParameter("application/json", JsonSerializerExtensions.SerializeObject(body), ParameterType.RequestBody);
            var reponse = await client.ExecuteAsync(request);
            if (reponse.StatusCode != HttpStatusCode.OK)
            {
                throw new HttpRequestException($"Unexpected response, status code: {reponse.StatusCode}, error message: {reponse.ErrorMessage} .", reponse.ErrorException);
            }

            var result = JsonSerializerExtensions.DeserializeObject<T>(reponse.Content);
            return result;
        }
    }
}
