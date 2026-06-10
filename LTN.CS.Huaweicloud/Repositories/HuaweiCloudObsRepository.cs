using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using LTN.CS.Base;
using LTN.CS.Huaweicloud.ConfigurableOptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OBS;
using OBS.Model;
using Serilog;

namespace LTN.CS.Huaweicloud.Repositories
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Huaweicloud.Repositories/HuaweiCloudObsRepository 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/8 18:59:47
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/8 18:59:47
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class HuaweiCloudObsRepository  : IHuaweiCloudObsRepository
    {
        private readonly ILogger<HuaweiCloudObsRepository> log;
        private HuaweiObsConnectionConfig huaweiObsConnectionConfig;
        private ObsClient _obsClient;
        public ObsClient obsClient
        {
            get
            {
                if (_obsClient == null)
                {
                    _obsClient = new ObsClient(huaweiObsConnectionConfig.AccessKey, huaweiObsConnectionConfig.SecretKey, huaweiObsConnectionConfig.EndPoint);
                }
                return _obsClient;
            }
        }

        public HuaweiCloudObsRepository(ILogger<HuaweiCloudObsRepository> _log)
        {
            log = _log;
            huaweiObsConnectionConfig = App.Configuration.GetSection("HuaweiObsConfig").Get<HuaweiObsConnectionConfig>();
        }

        public (bool result, string objectUrl) PutObject(string filePath, string objectName)
        {
            try
            {
                PutObjectRequest request = new PutObjectRequest()
                {
                    BucketName = huaweiObsConnectionConfig.BucketName,
                    ObjectKey = objectName,
                    FilePath = filePath,
                };
                PutObjectResponse response = obsClient.PutObject(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    return (true, response.ObjectUrl);
                }
                else
                {
                    log.LogError($"上传失败 {response.StatusCode}");
                    return (false, "");
                }
            }
            catch (ObsException ex)
            {
                log.LogError($"{objectName} {ex.Message}");
                log.LogError("Exception errorcode: {0}, when put object.", ex.ErrorCode);
                log.LogError("Exception errormessage: {0}", ex.ErrorMessage);
            }
            return (false, "");
        }

        public (bool result, string objectUrl) PutObject(Stream stream, string objectName)
        {
            try
            {
                PutObjectRequest request = new PutObjectRequest()
                {
                    BucketName = huaweiObsConnectionConfig.BucketName,
                    ObjectKey = objectName,
                    InputStream = stream,
                };
                PutObjectResponse response = obsClient.PutObject(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    return (true, response.ObjectUrl);
                }
                else
                {
                    log.LogError($"上传失败 {response.StatusCode}");
                    return (false, "");
                }
            }
            catch (ObsException ex)
            {
                log.LogError($"{objectName} {ex.Message}");
                log.LogError("Exception errorcode: {0}, when put object.", ex.ErrorCode);
                log.LogError("Exception errormessage: {0}", ex.ErrorMessage);
            }
            return (false, "");
        }

        public (bool result, string objectUrl) CreateFolder(string objectKey)
        {
            // 创建文件夹
            try
            {
                PutObjectRequest request = new PutObjectRequest()
                {
                    BucketName = huaweiObsConnectionConfig.BucketName,
                    ObjectKey = objectKey,
                };
                PutObjectResponse response = obsClient.PutObject(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    return (true, response.ObjectUrl);
                }
                else
                {
                    log.LogError($"上传失败 {response.StatusCode}");
                    return (false, "");
                }
            }
            catch (ObsException ex)
            {
                log.LogError($"{objectKey} {ex.Message}");
                log.LogError("Exception errorcode: {0}, when put object.", ex.ErrorCode);
                log.LogError("Exception errormessage: {0}", ex.ErrorMessage);
            }
            return (false, "");
        }
    }
}
