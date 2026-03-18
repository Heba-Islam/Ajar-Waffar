using Ajar_Waffer.Shared.CommonResult;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiBaseController: ControllerBase
    {
        protected IActionResult HandleResult<T>(Result<T> result)
        {
            if (result == null)
                return StatusCode(500);

            return StatusCode(result.StatusCode, result);
        }

        protected IActionResult HandleResult(Result<object> result)
        {
            if (result == null)
                return StatusCode(500);

            return StatusCode(result.StatusCode, result);
        }

        //protected string GetEmailFromToken()
        //    => User.FindFirstValue(ClaimTypes.Email)!;
    }

}
