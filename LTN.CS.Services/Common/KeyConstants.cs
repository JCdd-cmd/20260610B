using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Castle.Components.DictionaryAdapter.Xml;

namespace LTN.CS.Services.Common
{
    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Services.Common/KeyConstants 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/3 8:25:13
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/3 8:25:13
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    public static class KeyConstants
    {
        public const string ValueKey = "Values";
        public const string IdentifyResultKey = "IdentifyResult";

        /// <summary>
        /// 光电信号
        /// </summary>
        public const string photoelectricKey1 = "NEWphotoelectric1";
        public const string photoelectricKey2 = "NEWphotoelectric2";
        public const string photoelectricKey3 = "NEWphotoelectric3";
        public const string photoelectricKey4 = "NEWphotoelectric4";
        public const string photoelectricKey5 = "NEWphotoelectric5";

        /// <summary>
        /// 钩爪信号
        /// </summary>
        public const string tricKey1 = "NEWtric1";
        public const string tricKey2 = "NEWtric2";
        public const string tricKey3 = "NEWtric3";
        /// <summary>
        ///  加料区就位
        /// </summary>
        public const string feedingKey = "NEWfeeding";
        /// <summary>
        /// 轧制号
        /// </summary>
        public const string lotNoKey = "NEWlotNo";
        /// <summary>
        /// 顺控号
        /// </summary>
        public const string plcSeqKey = "NEWplcSeq";
        /// <summary>
        /// 保存图片
        /// </summary>
        public const string saveImageKey1 = "NEWsaveImage1";
        public const string saveImageKey2 = "NEWsaveImage2";
        public const string saveImageKey3 = "NEWsaveImage3";

        //public const string leaveCamera1 = "NEWleaveCamera1";
        //public const string leaveCamera2 = "NEWleaveCamera2";
        //public const string leaveCamera3 = "NEWleaveCamera3";

        /// <summary>
        /// 
        /// </summary>
        public const string valueKey = "NEWValues";
        public const string valueKeyPDI = "NEWvalueKeyPDI";
        public const string connectStateKey = "NEWconnectState";
        public const string industrialCameraPhotoKey = "NEWindustrialCameraPhoto";
        public const string industrialCameraPhotoKey2 = "NEWindustrialCameraPhoto2";
        public const string industrialCameraPhotoKey3 = "NEWindustrialCameraPhoto3";
        public const string l1PlcKey = "NEWl1Plc";

        public const string localPlc1Key = "NEWlocalPlc1";
        public const string localPlc2Key = "NEWlocalPlc2";
        public const string localPlc3Key = "NEWlocalPlc3";


        public const string heatNoStatusInfo1Key = "NEWHeatNoStatusInfo1";
        public const string heatNoStatusInfo2Key = "NEWHeatNoStatusInfo2";
        public const string heatNoStatusInfo3Key = "NEWHeatNoStatusInfo3";


        public const string billetLengthKey = "NEWbilletLength";
        public const string rollerSlabStateKey = "NEWrollerSlabState";

        public const string furnaceEntryPlanKey = "NEWfurnaceEntryPlan";
        public const string furnaceEntryKey = "NEWfurnaceEntry";


        public const string rollerSlabInfoKey = "NEWrollerSlabInfo";
        public const string rollerSlab6Key = "NEWrollerSlab6";
        public const string rollerSlab5Key = "NEWrollerSlab5";
        public const string rollerSlab4Key = "NEWrollerSlab4";
        public const string rollerSlab3Key = "NEWrollerSlab3";

        public const string recognitionKey = "NEWrecognition";
        public const string billetTotalKey = "NEWbilletTotal";

        public const string LocalSteelKey = "NEWLocalSteel";
        public const string LocalSteelKey3 = "NEWLocalSteelKey3";
        public const string LocalSteelKey4 = "NEWLocalSteelKey4";
        public const string LocalSteelKey5 = "NEWLocalSteelKey5";
        public const string LocalSteelKey6 = "NEWLocalSteelKey6";

        public const string RecognitionOperationMonitor = "NEWRecognitionOperationMonitor";//识别程序运行监控

        public const string CameraFaileldCount = "NEWCameraFaileldCount";//相机累计失败次数，当有一次成功要清零
        public const string CameraIntervalFaileldCount = "NEWCameraIntervalFaileldCount";//相机间隔失败次数，状态发生改变算一次
        public const string RecognitionFaileldCount = "NEWRecognitionFaileldCount";//识别累计失败次数，当有一次成功要清零
        public const string RecognitionIntervalFaileldCount = "NEWRecognitionIntervalFaileldCount";//识别间隔失败次数，状态发生改变算一次

        public const string TrackKey = "NEWTrackKey";//轨道信号
        public const string TrackSenderSignalKey1 = "NEWTrackSenderSignalKey1";//轨道sender信号1
        public const string TrackSenderSignalKey2 = "NEWTrackSenderSignalKey2";//轨道sender信号2
        public const string TrackSenderSignalKey3 = "NEWTrackSenderSignalKey3";//轨道sender信号3
        public const string UpdateHeatNoStatusInfoKey = "NEWUpdateHeatNoStatusInfoKey";//重新发送二级信号
        public const string TrackSignalKey = "NEWTrackSignalKey";//轨道信号
        public const string TrackDisplaySignalBase = "NEWTrackDisplaySignal";
        public const string TrackDisplaySignal1 = "NEWTrackDisplaySignal1";
        public const string TrackDisplaySignal2 = "NEWTrackDisplaySignal2";
        public const string TrackDisplaySignal3 = "NEWTrackDisplaySignal3";

        public const string LocalPDIHeatNo = "NEWLocalPDIHeatNo";
        public const string LocalPDICount = "NEWLocalPDICount";
        public const string LocalPDIIndex = "NEWLocalPDIIndex";
        public const string LocalPDIType = "NEWLocalPDIType";

        //public const string LocalPDIHeatNoPW = "NEWLocalPDIHeatNoTS";
        //public const string LocalPDIHeatNoXM1 = "NEWLocalPDIHeatNoXM1";
        //public const string LocalPDIHeatNoXM2 = "NEWLocalPDIHeatNoXM2";
        public const string LocalPDIHeatNoPW = "NEWLocalPDIHeatNoTS";
        public const string LocalPDIHeatNoXM1 = "NEWLocalPDIHeatNoXM5";
        public const string LocalPDIHeatNoXM2 = "NEWLocalPDIHeatNoXM6";
        //public const string LocalPDICountPW = "NEWLocalPDICountTS";
        //public const string LocalPDICountXM1 = "NEWLocalPDICountXM1";
        //public const string LocalPDICountXM2 = "NEWLocalPDICountXM2";
        public const string LocalPDICountPW = "NEWLocalPDICountTS";
        public const string LocalPDICountXM1 = "NEWLocalPDICountXM5";
        public const string LocalPDICountXM2 = "NEWLocalPDICountXM6";

        //public const string LocalPDIIndexPW = "NEWLocalPDIIndexTS";
        //public const string LocalPDIIndexXM1 = "NEWLocalPDIIndexXM1";
        //public const string LocalPDIIndexXM2 = "NEWLocalPDIIndexXM2";

        public const string LocalPDIIndexPW = "NEWLocalPDIIndexTS";
        public const string LocalPDIIndexXM1 = "NEWLocalPDIIndexXM5";
        public const string LocalPDIIndexXM2 = "NEWLocalPDIIndexXM6";
        //public const string LocalPDITypePW = "NEWLocalPDITypeTS";
        //public const string LocalPDITypeXM1 = "NEWLocalPDITypeXM";
        //public const string LocalPDITypeXM2 = "NEWLocalPDITypeXM2";
        public const string LocalPDITypePW = "NEWLocalPDITypeTS";
        public const string LocalPDITypeXM1 = "NEWLocalPDITypeXM5";
        public const string LocalPDITypeXM2 = "NEWLocalPDITypeXM6";










    }
}
