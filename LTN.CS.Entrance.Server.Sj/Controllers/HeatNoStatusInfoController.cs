using LTN.CS.Base;
using LTN.CS.Base.IDGenerator;
using LTN.CS.Base.Redis;
using LTN.CS.DatabaseAccessor.Repositories;
using LTN.CS.Entrance.Server.Base.Controllers;
using LTN.CS.Services.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LTN.CS.Entrance.Server.Zb.Controllers
{
    /// <summary>
    /// 识别炉号状态信息
    /// </summary>
    [ApiExplorerSettings(GroupName = "BM")]
    public class HeatNoStatusInfoController : BaseApiController
    {
        private ILogger<HeatNoStatusInfoController> _logger;
        private IConfiguration _configuration;
        private HeatNoStatusInfoRepository _heatNoStatusInfoRepository;
        public HeatNoStatusInfoController(ILogger<HeatNoStatusInfoController> logger)
        {
            _logger = logger;
            _heatNoStatusInfoRepository = App.Resolve<HeatNoStatusInfoRepository>();
        }
        /// <summary>
        /// 根据路径获取图片
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        [HttpGet("image/{filePath}")]
        public IActionResult GetImage(string filePath)
        {
            try
            {
                // 检查文件是否存在
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound();
                }

                // 读取文件到内存流
                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);

                // 返回文件
                return File(fileBytes, "image/jpeg"); // 或者使用适当的 MIME 类型
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest();
            }
        }
    }
}
