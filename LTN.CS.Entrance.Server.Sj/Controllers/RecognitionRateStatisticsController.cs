using LTN.CS.Base;
using LTN.CS.Entrance.Server.Base.Controllers;
using LTN.CS.Model.Dtos;
using LTN.CS.Services.Repository;
using LTN.CS.Services.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LTN.CS.Entrance.Server.Zb.Controllers
{
    /// <summary>
    /// 识别率
    /// </summary>
    [ApiExplorerSettings(GroupName = "BM")]
    public class RecognitionRateStatisticsController : BaseApiController
    {
        private ILogger<RecognitionRateStatisticsController> _logger;
        private IConfiguration _configuration;
        private HeatNoStatusInfoRepository _heatNoStatusInfoRepository;
        private IRp_RecognitionRateStatisticsService _rp_RecognitionRateStatisticsService;
        public RecognitionRateStatisticsController(ILogger<RecognitionRateStatisticsController> logger)
        {
            _logger = logger;
            _heatNoStatusInfoRepository = App.Resolve<HeatNoStatusInfoRepository>();
            _rp_RecognitionRateStatisticsService = App.ResolveKeyed<IRp_RecognitionRateStatisticsService>("Rp_ZbRecognitionRateStatisticsService");
        }

        /// <summary>
        /// 识别率分析
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        [HttpPost("QueryRecognitionRateStatisticsGroupDayTotal")]
        public async Task<IActionResult> QueryRecognitionRateStatisticsGroupDayTotalAsync(QueryRecognitionRateStatisticsDto queryRecognitionRateStatisticsDto)
        {
            try
            {
                if (_rp_RecognitionRateStatisticsService != null)
                {
                    var ret1 = await _rp_RecognitionRateStatisticsService.QueryRecognitionRateStatisticsGroupDayTotalAsync(queryRecognitionRateStatisticsDto.StartTime, queryRecognitionRateStatisticsDto.EndTime.AddDays(-1));
                    return OkResult(ret1);
                }
                else
                {
                    return NoContent();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest();
            }
        }
        /// <summary>
        /// 识别率分析
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        [HttpPost("QueryRecognitionRateStatisticsTotal")]
        public async Task<IActionResult> QueryRecognitionRateStatisticsTotalAsync(QueryRecognitionRateStatisticsDto queryRecognitionRateStatisticsDto)
        {
            try
            {
                if (_rp_RecognitionRateStatisticsService != null)
                {
                    var ret1 = await _rp_RecognitionRateStatisticsService.QueryRecognitionRateStatisticsTotalAsync(queryRecognitionRateStatisticsDto.StartTime, queryRecognitionRateStatisticsDto.EndTime);
                    return OkResult(ret1);
                }
                else
                {
                    return NoContent();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest();
            }
        }

        /// <summary>
        /// 识别率分析
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        [HttpPost("QueryRecognitionRateStatistics")]
        public async Task<IActionResult> QueryRecognitionRateStatisticsAsync(QueryRecognitionRateStatisticsDto queryRecognitionRateStatisticsDto)
        {
            try
            {
                if (_rp_RecognitionRateStatisticsService != null)
                {
                    var ret1 = await _rp_RecognitionRateStatisticsService.QueryRecognitionRateStatisticsAsync(queryRecognitionRateStatisticsDto.StartTime, queryRecognitionRateStatisticsDto.EndTime);
                    return OkResult(ret1);
                }
                else
                {
                    return NoContent();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest();
            }
        }
    }
}
