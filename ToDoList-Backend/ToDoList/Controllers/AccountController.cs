using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ToDoList.Core.DTOs.Request.SSO;
using ToDoList.Core.DTOs.Response;
using ToDoList.Core.Interfaces.Services;
using ToDoList.EF.Implementations.Extentions;

namespace ToDoList.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController(IAuthenticationService authenticationService) : ControllerBase
    {
        private void SetCookie(string key, string value,DateTime exp, bool httpOnly = false)
        {
            var cookieOpts = new CookieOptions
            {
                Secure = true,
                SameSite = SameSiteMode.None,
                HttpOnly = httpOnly,
                Expires = exp.ToUniversalTime()
            };
            Response.Cookies.Append(key, value, cookieOpts);
        }
      
        [HttpPost("register")]
        public async Task<ActionResult<Result<bool>>>SignUp(SignUpDto signUpDto)
        {
            var result = await authenticationService.SignUp(signUpDto);
            return result.Success?Ok(result): BadRequest(result);
        }
        [HttpPost("login")]
        public async Task<IActionResult>Login(LoginDto loginDto)
        {
            var result = await authenticationService.LoginAsync(loginDto);
            if (result.Success&&result.Data!.IsConfirmed)
            {
                SetCookie("id", result.Data.Id.ToString(), DateTime.UtcNow.AddDays(2));
                SetCookie("fullName", result.Data.FullName, DateTime.UtcNow.AddDays(2));
                SetCookie("email", result.Data.Email, DateTime.UtcNow.AddDays(2));
                SetCookie("token", result.Data.Token,DateTime.UtcNow.AddDays(2),true);
                SetCookie("refToken", result.Data.RefToken, DateTime.UtcNow.AddDays(2),true);
            }
            return result.Success?Ok(result.Data.IsConfirmed==false?result:""): Unauthorized(result);
        }
        [HttpPost("otp")]
        public async Task<ActionResult<Result<bool>>> SendOtpEmail(OtpEmailDto otpEmail)
        {
            var result = await authenticationService.SendOtp(otpEmail);
            return result.Success ? Ok(result) : BadRequest(result);

        }
        [HttpPost("otp/verification")]
        public async Task<ActionResult<Result<bool>>>VerifyOtp(OtpVerificationDto otpVerificationDto)
        {
            var result = await authenticationService.VerifyOtp(otpVerificationDto);
            return result.Success ? Ok(result) : BadRequest(result);
        }
        [Authorize]
        [HttpDelete("sign-out")]
        public async Task<ActionResult<bool>>SignOut()
        {
            var id = User.GetUserId();
            if (id == -1)
            {
                return Unauthorized();
            }
            if (!Request.Cookies.TryGetValue("refToken", out string? refToken))
            {
                return Ok();
            }
            var result= await authenticationService.SignOut(id, new RefreshTokenDto() { RefToken=refToken});
            if (result.Success )
            {
                SetCookie("id", "", DateTime.UtcNow.AddDays(-1));
                SetCookie("fullName", "", DateTime.UtcNow.AddDays(-1));
                SetCookie("email", "", DateTime.UtcNow.AddDays(-1));
                SetCookie("token", "", DateTime.UtcNow.AddDays(-1), true);
                SetCookie("refToken", "", DateTime.UtcNow.AddDays(-1),true);
            }
            return result.Success? Ok(result):BadRequest(result);
        }
        [HttpPut("tokens")]
        public async Task<IActionResult>GetNewTokens()
        {
            if(!Request.Cookies.TryGetValue("refToken",out string? refToken))
            {
                return Unauthorized("Your session has been expired");
            }
           
            var result=await authenticationService.GetNewTokens(new RefreshTokenDto { RefToken=refToken});

            if (result.Success )
            {
                SetCookie("id", result.Data.Id.ToString(),DateTime.UtcNow.AddDays(2));
                SetCookie("fullName", result.Data.FullName, DateTime.UtcNow.AddDays(2));
                SetCookie("email", result.Data.Email, DateTime.UtcNow.AddDays(2));
                SetCookie("token", result.Data.Token, DateTime.UtcNow.AddDays(2), true);
                SetCookie("refToken", result.Data.RefToken, DateTime.UtcNow.AddDays(2),true);
            }
            return result.Success ? Ok() : Unauthorized(result);
        }
    }
}
