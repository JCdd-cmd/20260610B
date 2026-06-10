using LTN.CS.Model;
using LTN.CS.Model.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LTN.CS.Entrance.Server.Base.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class BaseApiController : ControllerBase
    {
        [NonAction]
        public IActionResult OkResult(object data = null, int Code = ErrorCodeConstants.OK, object message = null)
        {
            var result = new ApiResultModel { ReturnCode = Code, Data = data, Message = message };
            result.IsSuccess = Code == ErrorCodeConstants.OK;
            return Ok(result);
        }
    }
}
