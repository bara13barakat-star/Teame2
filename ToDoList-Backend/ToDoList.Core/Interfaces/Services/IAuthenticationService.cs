using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Core.DTOs.Request.SSO;
using ToDoList.Core.DTOs.Response;
using ToDoList.Core.DTOs.Response.SSO;

namespace ToDoList.Core.Interfaces.Services
{
    public interface IAuthenticationService
    {
        Task<Result<AuthDto>> LoginAsync(LoginDto loginDto);
        Task<Result<bool>> SignUp(SignUpDto signupDto);
        Task<Result<bool>> SendOtp(OtpEmailDto otpEmailDto);
        Task<Result<bool>>VerifyOtp(OtpVerificationDto otpVerificationDto);
        Task<Result<bool>> SignOut(int userId, RefreshTokenDto refreshTokenDto);
        Task<Result<AuthDto>>GetNewTokens( RefreshTokenDto refreshtokenDto);




    }
}
