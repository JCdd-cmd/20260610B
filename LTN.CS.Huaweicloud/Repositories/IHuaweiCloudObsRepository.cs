using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Huaweicloud.Repositories
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Huaweicloud.Repositories/IHuaweiCloudObsRepository 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/8 18:59:24
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/8 18:59:24
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public interface IHuaweiCloudObsRepository
    {
        (bool result, string objectUrl) PutObject(string filePath, string objectName);
        (bool result, string objectUrl) PutObject(Stream stream, string objectName);
        (bool result, string objectUrl) CreateFolder(string objectKey);
    }
}
