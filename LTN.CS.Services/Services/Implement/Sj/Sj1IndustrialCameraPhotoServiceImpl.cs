using LTN.CS.Base;
using LTN.CS.Base.Extensions;
using LTN.CS.HardSDK.Models;
using LTN.CS.Model.Dtos;
using LTN.CS.Services.Common;
using LTN.CS.Services.Repository;
using LTN.CS.Services.Services.Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnifiedAutomation.UaBase;

namespace LTN.CS.Services.Services.Implement.Sj
{

    #region << 版 本 注 释 >>
    /// <summary>
    ///  版权所有 (c) 2024 江苏金恒信息科技股份有限公司  保留所有权利。
    ///  文件名:       LTN.CS.Services.Services.Implement/localSiemensS7ServiceImpl 
    ///  CLR版本:      4.0.30319.42000
    ///  机器名称:     NET-0005
    /// 
    ///  创建者：      024045 Administrator
    ///  创建时间：    2024/9/3 8:23:26
    ///  版本：        V1.0.0
    ///  描述：
    /// 
    ///  修改人：      Administrator
    ///  时间：        2024/9/3 8:23:26
    ///  版本：
    ///  修改说明：
    /// 
    /// </summary>
    #endregion << 版 本 注 释 >>
    [AppService(ServiceType = typeof(ITimerService), Lifetime = ServiceLifetime.Transient, Identifier = "Sj1IndustrialCameraPhotoService")]
    public class Sj1IndustrialCameraPhotoServiceImpl : BaseIndustrialCameraPhotoServiceImpl, ITimerService
    {

        private readonly ILogger<Sj1IndustrialCameraPhotoServiceImpl> _logger;
        public event EventHandler IdentifyEndEvent;
        public bool isContinuesTrigger = false;
        public Sj1IndustrialCameraPhotoServiceImpl(IServiceProvider serviceProvider,
            SystemLogRepository systemLogRepository,
            CameraParameterInfoRepository cameraParameterInfoRepository,
            int period) 
            : base(serviceProvider, systemLogRepository, cameraParameterInfoRepository, period)
        {
            _logger = _serviceProvider.GetService(typeof(ILogger<Sj1IndustrialCameraPhotoServiceImpl>)) as ILogger<Sj1IndustrialCameraPhotoServiceImpl>;

        }

        public override int GetTakePhotoCount()//一次触发拍几张
        {
            return App.Configuration.GetSection("AppSettings:ContinuousTakePhotoCount2").Get<int>();
        }

        public override IndustrialCameraConfig GetIndustrialCameraConfig()//相机配置获取
        {
            return App.Configuration.GetSection("IndustrialCameraConfig1").Get<IndustrialCameraConfig>();
        }

        public override async Task<bool> GetIsTakePhotoImage()//判断是否拍照（GXLocalSiemensS7ServiceImpl光电触发信号存入redis）
        {
            if (CommonMemoryCache.collectDataValueDic.TryGetValue(KeyConstants.saveImageKey1, out var collectDataValue1))
            {
                return collectDataValue1.CollectValue.ParseToBool();//触发拍照
            }
            else
            {
                var collectDataValue = await GetCollectDataValue(KeyConstants.saveImageKey1);
                if (collectDataValue != null)
                {
                    return collectDataValue.CollectValue.ParseToBool();
                }
            }
            return false;
        }

        public override async Task<bool> GetIsSetTriggerSoftware()
        {
            try
            {
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            return await GetIsTakePhotoImage();
        }


        public override async Task<bool> GetIsGetImageBuffer()
        {
            return await GetIsTakePhotoImage() || isContinuesTrigger || await GetIsSetTriggerSoftware();
        }

        public override async Task SaveImageValue()
        {
            await SaveCollectDataValue(KeyConstants.saveImageKey1, "拍照状态1", true, false, "");
        }


        /// <summary>
        ///  获取模型地址
        /// </summary>
        /// <returns></returns>
        public override async Task<string> GetAiHttpAddresses()
        {
            return App.Configuration.GetSection("AppSettings:AiHttpAddresses").Get<string>();
        }

        public override Task CheckSetPhotoTriggerConfig()
        {
            if (isContinuesTrigger)
            {
                isContinuesTrigger = false;
                _industrialCameraServiceImpl.SetTriggerMode(isContinuesTrigger);
            }
            return base.CheckSetPhotoTriggerConfig();
        }

        #region 调用识别模型，发送综合二级

        public override async Task TakePhotoAsync(List<TakePhotoPathDto> takePhotoPathDtos)
        {
            try
            {
                Stopwatch stopwatch1 = Stopwatch.StartNew();
                await AddLogContentAsync($"图片到达 {GetIndustrialCameraName()}  开始处理  ======");
                //钢坯到达识别区，更新炉次状态信息
                //await _heatNoStatusInfoRepository.UpdateAsync(x => new HeatNoStatusInfo()
                //{
                //    dataSendState = Model.Enum.DataSendState.NoSent,
                //    heatNoState = Model.Enum.HeatNoState.Unknown,
                //    info2 = "占用识别区"
                //}, x => x.heatNoState == Model.Enum.HeatNoState.InIdentifyArea && x.camera_number == GetIndustrialCameraSerialNumber());

                //HeatNoStatusInfo heatNoStatusInfo = await IdentifyPhotoStartHandle();//相机参数初始化1
                //heatNoStatusInfo.dataSendState = DataSendState.WaitingSent;
                //if (takePhotoPathDtos.Any())//相机设备不为空
                //{
                //    var temp = takePhotoPathDtos.FirstOrDefault();
                //    if (!string.IsNullOrWhiteSpace(temp.fileName) && temp.fileName.Length > 8)
                //    {
                //        heatNoStatusInfo.photo_obs_address = $"{_obsFilePrefixPath}{temp.fileName.Substring(0, 8)}/{temp.fileName}";
                //    }
                //    heatNoStatusInfo.file_name = temp.fileName;
                //    heatNoStatusInfo.photo_address = temp.photo_address;
                //}

                ////拿到现场录入的当前生产炉号
                //string localPDI = "";
                //if (_station == "gx")
                //{
                //    var localPDIHeatNo = await redisRepository.HashGetAsync<string>($"{KeyConstants.valueKeyPDI}", KeyConstants.LocalPDIHeatNoXM1);
                //    var LocalPDICount = await redisRepository.HashGetAsync<string>($"{KeyConstants.valueKeyPDI}", KeyConstants.LocalPDICountXM1);
                //    var LocalPDIType = await redisRepository.HashGetAsync<string>($"{KeyConstants.valueKeyPDI}", KeyConstants.LocalPDITypeXM1);
                //    if (!string.IsNullOrEmpty(localPDIHeatNo) && !string.IsNullOrEmpty(LocalPDICount) && int.TryParse(LocalPDICount, out int count) && int.TryParse(LocalPDIType, out int typeCount))
                //    {
                //        localPDI = localPDIHeatNo;
                //        heatNoStatusInfo.heat_no = localPDI;
                //        heatNoStatusInfo.reference_heat_no = localPDI;
                //        heatNoStatusInfo.reference_heat_no2 = localPDI;
                //        heatNoStatusInfo.total_billet = count;
                //        heatNoStatusInfo.type = typeCount;
                //        await AddLogContentAsync($"修磨5#区获取到现场计划炉号 {localPDIHeatNo}");
                //    }
                //}

                ////现场录入炉号了，就用录入的炉号。没录入就自己去找
                //pl_blank_finishing pdiInfo2 = null;
                //if (!string.IsNullOrEmpty(localPDI))
                //{
                //    pdiInfo2 = await _pdiRepository.QueryByHeatNoAsync(localPDI);

                //    if (pdiInfo2 == null)
                //    {
                //        pdiInfo2 = await _pdiRepository.QueryByHeatNoAsync(heatNoStatusInfo.identify_heat_no);
                //    }
                //}
                //else
                //{
                //    pdiInfo2 = await _pdiRepository.QueryByHeatNoAsync(heatNoStatusInfo.identify_heat_no);
                //}

                //if (pdiInfo2 != null)
                //{
                //    heatNoStatusInfo.heat_no = pdiInfo2.HEATNO;
                //    heatNoStatusInfo.reference_heat_no = pdiInfo2.HEATNO;
                //    heatNoStatusInfo.reference_heat_no2 = pdiInfo2.HEATNO;
                //}
                ////调用模型接口，返回识别结果2
                heatNoStatusInfo = await RequestIdentifyInterface(heatNoStatusInfo, takePhotoPathDtos.Select(x => x.photo_address).ToList());

                //if (pdiInfo2 == null)//识别后再找一遍
                //{
                //    pdiInfo2 = await _pdiRepository.QueryByHeatNoAsync(heatNoStatusInfo.identify_heat_no);
                //}

                //if (pdiInfo2 != null)
                //{
                //    heatNoStatusInfo.heat_no = pdiInfo2.HEATNO;
                //    heatNoStatusInfo.reference_heat_no = pdiInfo2.HEATNO;
                //    heatNoStatusInfo.reference_heat_no2 = pdiInfo2.HEATNO;

                //    if (pdiInfo2.HEATNO == heatNoStatusInfo.identify_heat_no)
                //    {
                //        heatNoStatusInfo.checkState = CheckState.CheckSuccess;
                //    }
                //    else
                //    {
                //        heatNoStatusInfo.checkState = Model.Enum.CheckState.CheckFailure;
                //    }

                //    heatNoStatusInfo.STEEL_KIND = pdiInfo2.STEEL_KIND;
                //    heatNoStatusInfo.ORDERNO = pdiInfo2.ORDERNO;
                //    heatNoStatusInfo.billet_length = (int)(pdiInfo2.LENGTH);
                //}
                //else
                //{
                //    if (!string.IsNullOrEmpty(localPDI) && localPDI == heatNoStatusInfo.identify_heat_no)//计划中找不到，但是现场录入炉号和识别一致也算对
                //    {
                //        heatNoStatusInfo.checkState = CheckState.CheckSuccess;
                //    }
                //    else if (!string.IsNullOrEmpty(localPDI))
                //    {
                //        heatNoStatusInfo.checkState = Model.Enum.CheckState.CheckFailure;
                //    }
                //}

                //if (!heatNoStatusInfo.info2.Contains("|图片无有效端面"))
                //{
                //    if (_station == "gx")
                //    {
                //        var localPDICountHeatNo = await redisRepository.HashGetAsync<int>($"{KeyConstants.valueKeyPDI}", KeyConstants.LocalPDIIndexXM1);
                //        if (localPDICountHeatNo != -1)
                //        {
                //            heatNoStatusInfo.identify_index = localPDICountHeatNo + 1;
                //            redisRepository.HashSet<int>($"{KeyConstants.valueKeyPDI}", KeyConstants.LocalPDIIndexXM1, localPDICountHeatNo + 1);
                //        }
                //    }
                //}

                //heatNoStatusInfo = await IdentifyPhotoEndHandle(heatNoStatusInfo);

                //if (heatNoStatusInfo.info2.Contains("|图片无有效端面"))
                //{
                //    heatNoStatusInfo.dataSendState = DataSendState.NoSent;
                //    heatNoStatusInfo.kind = KindType.InvalidPicture;
                //    heatNoStatusInfo.heatNoState = HeatNoState.Error;
                //    await _heatNoStatusInfoRepository.UpdateAsync(heatNoStatusInfo);

                //    if (heatNoStatusInfo.info2.Contains("拍摄不清晰"))
                //    {
                //        IdentifyEndEvent?.Invoke(heatNoStatusInfo, new EventArgs());
                //    }

                //    stopwatch1.Stop();
                //    await AddLogContentAsync($"{heatNoStatusInfo.identify_heat_no} {heatNoStatusInfo.reference_heat_no} {GetIndustrialCameraName()} 图片处理结束,此次图片无有效断面 耗时{stopwatch1.ElapsedMilliseconds}ms");
                //    return;
                //}

                //await redisRepository.HashSetAsync(KeyConstants.heatNoStatusInfo1Key, Model.Enum.HeatNoState.InIdentifyArea.ToString(), heatNoStatusInfo);

                //IdentifyEndEvent?.Invoke(heatNoStatusInfo, new EventArgs());

                //stopwatch1.Stop();
                //await AddLogContentAsync($"{heatNoStatusInfo.identify_heat_no} {heatNoStatusInfo.reference_heat_no} {GetIndustrialCameraName()} 图片处理结束 耗时{stopwatch1.ElapsedMilliseconds}ms");
                ////发送综合二级
                //await IdentificationResultSendingHandle(heatNoStatusInfo);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        #endregion


        #region 辊道信号联锁

        public override void TrackUpdateSignal(bool value)
        {
            //轨道连锁信号队列
            //TrackDataValue trackDataValue = new TrackDataValue()
            //{
            //    CollectValue = value,
            //    Update = true
            //};
            //redisRepository.HashSetAsync<TrackDataValue>(KeyConstants.TrackKey, KeyConstants.TrackSenderSignalKey1, trackDataValue);
        }

        #endregion

        //public override async Task<ReferenceHeatNoInfoDto> GetReferenceHeatNoInfoDtoAsync(string heatNo)
        //{
        //    ReferenceHeatNoInfoDto referenceHeatNoInfoDto = null;
        //    try
        //    {
        //        var pdiInfo2 = await _pdiRepository.QueryByHeatNoAsync(heatNo);
        //        if (pdiInfo2 != null)
        //        {
        //            referenceHeatNoInfoDto = new ReferenceHeatNoInfoDto();
        //            referenceHeatNoInfoDto.heat_no = pdiInfo2.HEATNO;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, ex.Message);
        //    }
        //    return referenceHeatNoInfoDto;
        //}

        //private async Task IdentificationResultSendingHandle(HeatNoStatusInfo heatNoStatusInfo)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(heatNoStatusInfo.identify_heat_no) || string.IsNullOrEmpty(heatNoStatusInfo.identify_flow_seq_no))
        //        {
        //            await AddLogContentAsync($"取消发送给综合二级，无效数据. key:{_station}_xm5 value: {heatNoStatusInfo.identify_heat_no} {heatNoStatusInfo.identify_flow_seq_no}");
        //            heatNoStatusInfo.dataSendState = Model.Enum.DataSendState.NoSent;
        //            heatNoStatusInfo.heatNoState = Model.Enum.HeatNoState.LeaveIdentifyArea;
        //            await _heatNoStatusInfoRepository.UpdateAsync(heatNoStatusInfo);
        //            return;
        //        }

        //        await UploadPhoto(heatNoStatusInfo);//上传obs

        //        if (string.IsNullOrEmpty(heatNoStatusInfo.identify_flow_seq_no) || heatNoStatusInfo.identify_flow_seq_no.StartsWith("000"))//自动设置流水号
        //        {
        //            heatNoStatusInfo.identify_flow_seq_no = await _heatNoStatusInfoRepository.QueryFlowSeqNoAsync(heatNoStatusInfo.identify_heat_no);
        //        }

        //        SendHeatNoStatusInfo sendInfo = new SendHeatNoStatusInfo()
        //        {
        //            identify_heat_no = heatNoStatusInfo.identify_heat_no,
        //            identify_flow_seq_no = heatNoStatusInfo.identify_piece_id == "-1" ? heatNoStatusInfo.identify_flow_seq_no : heatNoStatusInfo.identify_flow_seq_no + heatNoStatusInfo.identify_piece_id,
        //            photo_path = heatNoStatusInfo.identify_photo_address,
        //            heat_no = heatNoStatusInfo.heat_no,
        //            total_billet = heatNoStatusInfo.total_billet
        //        };

        //        if (_station == "gx")
        //        {
        //            if (heatNoStatusInfo.type == 1)
        //            {
        //                sendInfo.work_type = "全磨1遍";
        //            }
        //            else if (heatNoStatusInfo.type == 2)
        //            {
        //                sendInfo.work_type = "全磨2遍";
        //            }
        //            else if (heatNoStatusInfo.type == 3)
        //            {
        //                sendInfo.work_type = "点磨";
        //            }
        //            else if (heatNoStatusInfo.type == 4)
        //            {
        //                sendInfo.work_type = "角磨1遍";
        //            }
        //            else if (heatNoStatusInfo.type == 5)
        //            {
        //                sendInfo.work_type = "角磨2遍";
        //            }

        //            redisRepository.Publish<SendHeatNoStatusInfo>(_station + "_xm5", sendInfo);//发送给二级
        //            await AddLogContentAsync($"发送给综合二级成功. key:{_station}_xm5 value: {heatNoStatusInfo.identify_heat_no} {heatNoStatusInfo.identify_flow_seq_no}");
        //        }

        //        heatNoStatusInfo.dataSendState = Model.Enum.DataSendState.Sent;
        //        heatNoStatusInfo.heatNoState = Model.Enum.HeatNoState.LeaveIdentifyArea;

        //        await _heatNoStatusInfoRepository.UpdateAsync(heatNoStatusInfo);

        //        await redisRepository.HashSetAsync(KeyConstants.heatNoStatusInfo1Key, Model.Enum.HeatNoState.LeaveIdentifyArea.ToString(), heatNoStatusInfo);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, ex.Message);
        //    }
        //}






    }




}
