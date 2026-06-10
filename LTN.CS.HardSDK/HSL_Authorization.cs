using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LTN.CS.HardSDK
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.HardSDK/HSL_Authorization 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/2 16:24:49
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/2 16:24:49
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class HSL_Authorization
    {
        private static string pub_key = "MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQDdM90wcb2dL6G9juFvKuQkjHlxkPcWVSHCblBkewLPM6jMg" +
           "XGY5pzz2mUg3yPwPVc/iTeiQ9E9r8vHQbsSPP50QN/zU6CfpX2Tfdj9ylDrjc6ccZiOJss5hJspGaldXc9PaPvs978+UOWvAdqWC9AcN0jGBUIdJq8Jk9z61Q9vkQIDAQAB";
        public static bool SetAuthorizationCode()
        {
            string data = "F12D4929B93E782405627CAF8C6B43D338BBFF4AE74BF28E24051E89B2DC8F45ED5F52D8F76F5544";
            var code = HslCommunication.BasicFramework.SoftSecurity.MD5Decrypt(data, pub_key.Substring(0, 8));
            if (HslCommunication.Authorization.SetAuthorizationCode(code))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
