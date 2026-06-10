using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.Model
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Model/Constants 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/10/26 21:43:20
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/10/26 21:43:20
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class ErrorCodeConstants
    {
        public const int Ask = -999;    //询问
        public const int Error = -1;    //异常
        public const int OK = 2000;     //成功
        public const int BadRequest = 4000;   //验证失败
        public const int NotFound = 4004;  //不存在
        public const int Unauthoriz = 4001;  //未授权
    }
}
