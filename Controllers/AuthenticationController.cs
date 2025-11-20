using Microsoft.AspNetCore.Mvc;
using WinITTask.Model.RequestBody;
using WinITTask.Services;

namespace WinITTask.Controllers
{
    [Route("api")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly AuthenticationService auth;
        public AuthenticationController(AuthenticationService auth)
        {
            this.auth = auth;
        }

        [HttpPost("createuser")]
        public IActionResult createuser(SignupRequest request)
        {
            
            return Ok(auth.signup(request));
        }
    }
}
