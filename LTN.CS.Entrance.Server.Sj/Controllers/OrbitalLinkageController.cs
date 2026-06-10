using System.Windows.Forms;
using LTN.CS.Base;
using LTN.CS.Base.IDGenerator;
using LTN.CS.Base.Redis;
using LTN.CS.DatabaseAccessor.Repositories;
using LTN.CS.Entrance.Server.Base.Controllers;
using LTN.CS.Model.Dtos;
using LTN.CS.Model.Entities.Identify;
using LTN.CS.Services.Common;
using LTN.CS.Services.Repository;
using LTN.CS.Services.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LTN.CS.Entrance.Server.Zb.Controllers
{
    /// <summary>
    /// 识别炉号状态信息
    /// </summary>
    [ApiExplorerSettings(GroupName = "BM")]
    public class OrbitalLinkageController : BaseApiController
    {
        private ILogger<OrbitalLinkageController> _logger;
        private IConfiguration _configuration;
        public IRedisRepository redisRepository = new RedisRepository();
        public OrbitalLinkageController(ILogger<OrbitalLinkageController> logger)
        {
            _logger = logger;
        }


        /// <summary>
        /// 设置轨道连锁1信号
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        [HttpPost("OrbitalLinkageSignal1")]
        public async Task<IActionResult> SetOrbitalLinkage1(TrackDataValue signal)
        {
            try
            {
                if (signal != null)
                {
                    redisRepository.HashSetAsync<TrackDataValue>(KeyConstants.TrackKey, KeyConstants.TrackSenderSignalKey1, signal);
                }
                return OkResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest();
            }
        }
        
        /// <summary>
        /// 设置轨道连锁1信号
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        [HttpPost("OrbitalLinkageSignal2")]
        public async Task<IActionResult> SetOrbitalLinkage2(TrackDataValue signal)
        {
            try
            {
                if (signal != null)
                {
                    redisRepository.HashSetAsync<TrackDataValue>(KeyConstants.TrackKey, KeyConstants.TrackSenderSignalKey2, signal);
                }
                return OkResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest();
            }
        }
        
        /// <summary>
        /// 设置轨道连锁1信号
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        [HttpPost("OrbitalLinkageSignal3")]
        public async Task<IActionResult> SetOrbitalLinkage3(TrackDataValue signal)
        {
            try
            {
                if (signal != null)
                {
                    redisRepository.HashSetAsync<TrackDataValue>(KeyConstants.TrackKey, KeyConstants.TrackSenderSignalKey3, signal);
                }
                return OkResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest();
            }
        }
    }
}
