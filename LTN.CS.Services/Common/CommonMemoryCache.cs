using System.Collections.Concurrent;
using System.Drawing;
using LTN.CS.Model.Configs;
using LTN.CS.Model.Entities.Identify;
using LTN.CS.Model.Enum;
using LTN.CS.Services.Services.Interface;

namespace LTN.CS.Services.Common
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Services.Common/CommonMemoryCache 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/3 8:24:52
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/3 8:24:52
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public class CommonMemoryCache
    {
       public static ConcurrentDictionary<string, CollectDataValue> collectDataValueDic = new ConcurrentDictionary<string, CollectDataValue>();
        public static ConcurrentDictionary<DeviceType, ITimerService> timerServiceDic = new ConcurrentDictionary<DeviceType, ITimerService>();

        public static ConcurrentQueue<Image> industrialCameraPhotoQueue1 = new ConcurrentQueue<Image>();
        public static ConcurrentQueue<Image> industrialCameraPhotoQueue2 = new ConcurrentQueue<Image>();
        public static ConcurrentQueue<Image> industrialCameraPhotoQueue3 = new ConcurrentQueue<Image>();


        public static ConcurrentQueue<HeatNoStatusInfo> heatNoStatusInfoQueue1 = new ConcurrentQueue<HeatNoStatusInfo>();
        public static ConcurrentQueue<HeatNoStatusInfo> heatNoStatusInfoQueue2 = new ConcurrentQueue<HeatNoStatusInfo>();
        public static ConcurrentQueue<HeatNoStatusInfo> heatNoStatusInfoQueue3 = new ConcurrentQueue<HeatNoStatusInfo>();

        public static ConcurrentQueue<HeatNoStatusInfo> identifyFailHeatNoStatusInfoQueue1 = new ConcurrentQueue<HeatNoStatusInfo>();
        public static ConcurrentQueue<HeatNoStatusInfo> identifyFailHeatNoStatusInfoQueue2 = new ConcurrentQueue<HeatNoStatusInfo>();
        public static ConcurrentQueue<HeatNoStatusInfo> identifyFailHeatNoStatusInfoQueue3 = new ConcurrentQueue<HeatNoStatusInfo>();


    }
}
