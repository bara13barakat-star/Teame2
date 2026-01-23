using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Core.DTOs.Request.SSO;
using ToDoList.Core.DTOs.Response;
using ToDoList.Core.DTOs.Response.SSO;
using ToDoList.Core.Entities;
using ToDoList.Core.Interfaces;
using ToDoList.Core.Interfaces.Services;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;

namespace ToDoList.EF.Implementations.Services
{
    public class AuthenticationService(IUnitOfWork unitOfWork,ITokenSerivce tokenSerivce,IConfiguration configurationManager,IMailSenderService mailSenderService) : IAuthenticationService
    {
        public async Task<Result<AuthDto>> LoginAsync(LoginDto loginDto)
        {
            var user=await unitOfWork.UserRepository.GetWhere(x=>x.Email==loginDto.Email).AsNoTracking().FirstOrDefaultAsync();
            if (user is null || !BCrypt.Net.BCrypt.EnhancedVerify(loginDto.Password, user.Password))
                return new("Invalid email or password");
            if (!user.IsConfirmed)
            {
                return new(new AuthDto(user.Id, user.FullName, user.Email, null, null, false));
            }
            var jwt = tokenSerivce.GenerateToken(user);
            var refreshToken = tokenSerivce.GenerateToken();
            if(await unitOfWork.RefreshTokenReposiory.CountAsync(x=>x.UserId==user.Id)>4)
            {
                await unitOfWork.RefreshTokenReposiory.DeleteAsync(x => x.UserId == user.Id);
            }
            var refToken = new RefreshToken
            {
                Token = refreshToken,
                ExpDate = DateTime.UtcNow.AddDays(int.Parse(configurationManager["RefToken:ExpInDays"]!)),
                UserId=user.Id,
            };
            try
            {
                await unitOfWork.RefreshTokenReposiory.AddAsync(refToken);
                await unitOfWork.SaveChangesAsync();
                return new(new AuthDto(user.Id, user.FullName, user.Email, jwt, refreshToken,user.IsConfirmed), "Login successful.");
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new("Something went wrong");
            }

        }

        public async Task<Result<bool>> SignUp(SignUpDto signupDto)
        {
            if (await unitOfWork.UserRepository.ExistsAsync(x => x.Email == signupDto.Email))
                return new("This email is already registered");
            var user = new User
            {
              Email=signupDto.Email,
              Password=BCrypt.Net.BCrypt.EnhancedHashPassword(signupDto.Password),
              FullName=signupDto.FullName,
              IsConfirmed=false
            };
            await unitOfWork.UserRepository.AddAsync(user);
            await unitOfWork.SaveChangesAsync();
            return new(true, "Registered successfully.");

        }
        public async Task<Result<bool>> SendOtp(OtpEmailDto otpEmailDto)
        {
            var user = await unitOfWork.UserRepository.GetWhere(x => x.Email == otpEmailDto.Email && x.IsConfirmed == false).Include(x=>x.OtpEmail).AsNoTracking().FirstOrDefaultAsync();
            if (user is null)
                return new("User is not found");
            if (user.OtpEmail is not null&&user.OtpEmail.ExpDate>DateTime.UtcNow)
                return new(true);
            var otp = Random.Shared.Next(100000, 999999);
            var otpEmail = new OtpEmail()
            {
                ExpDate = DateTime.UtcNow.AddMinutes(2),
                Otp = otp,
                UserId = user.Id,

            };
            if (user.OtpEmail is not null)
                await unitOfWork.OtpEmailRepository.DeleteAsync(x => x.UserId == user.Id);
            string bodyOfMessage =
 @$"Dear {user.FullName},<br/><br/>
You have successfully signed up for our <b>ToDoList</b> web application.<br/>
Your verification code is: <b>{otp}</b><br/><br/>
Best regards,<br/>
<b>ToDoList Team</b>";
            var result = await mailSenderService.SendAsync(user.Email, "Email Confirmation",bodyOfMessage);
            if (result)
            {
                await unitOfWork.OtpEmailRepository.AddAsync(otpEmail);
                await unitOfWork.SaveChangesAsync();
                return new(true,"Verification code has been sent successfully");
            }
            else
            {
                return new("Something went wrong , try again");
            }
        }
        public async Task<Result<bool>> VerifyOtp(OtpVerificationDto otpVerificationDto)
        {
            var user=await unitOfWork.UserRepository.GetWhere(x=>x.Email==otpVerificationDto.Email&&!x.IsConfirmed).Include(x=>x.OtpEmail).FirstOrDefaultAsync();
            if(user is null ) {
                return new("User is not found");
            }
            if(user.OtpEmail is null || user.OtpEmail.ExpDate < DateTime.UtcNow||user.OtpEmail.Otp!=otpVerificationDto.Otp)
            {
                return new("Invalid Code");
            }
            await unitOfWork.OtpEmailRepository.DeleteAsync(x => x.UserId == user.Id);

            user.IsConfirmed = true;
            unitOfWork.UserRepository.Update(user);
            await unitOfWork.SaveChangesAsync();
            return new(true,"Verified Successfully");

        }
        public async Task<Result<bool>>SignOut(int userId , RefreshTokenDto refreshTokenDto)
        {
            if (!await unitOfWork.RefreshTokenReposiory.ExistsAsync(x => x.UserId == userId && x.Token == refreshTokenDto.RefToken))
                return new("Invalid token");
            await unitOfWork.RefreshTokenReposiory.DeleteAsync(x => x.UserId == userId && x.Token == refreshTokenDto.RefToken);
            return new(true);
        }
       public async Task<Result<AuthDto>> GetNewTokens( RefreshTokenDto refreshtokenDto)
        {
            var refreshToken=await unitOfWork.RefreshTokenReposiory.GetWhere(x=>x.Token==refreshtokenDto.RefToken).Include(x=>x.User).FirstOrDefaultAsync();
            if (refreshToken is not { IsActive: true })
                return new("Your session has been expired");
            refreshToken.Token = tokenSerivce.GenerateToken();
            refreshToken.ExpDate = DateTime.UtcNow.AddDays(int.Parse(configurationManager["RefToken:ExpInDays"]!));
            var jwt = tokenSerivce.GenerateToken(refreshToken.User);
            unitOfWork.RefreshTokenReposiory.Update(refreshToken);
            await unitOfWork.SaveChangesAsync();
            return new(new AuthDto(refreshToken.UserId, refreshToken.User.FullName, refreshToken.User.Email, jwt, refreshToken.Token, refreshToken.User.IsConfirmed));
        }

    }
}
