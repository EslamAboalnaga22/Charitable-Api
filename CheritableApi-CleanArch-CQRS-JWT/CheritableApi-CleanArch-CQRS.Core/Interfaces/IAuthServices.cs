using CheritableApi_CleanArch_CQRS_JWT.Core.ModelsSecurtiy;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces
{
    public interface IAuthServices
    {
        Task<AuthModel> RegisterAsync(RegisterModel model);
        //Task<bool> EmailVerificationAsync(EmailVerificationModel model);
        Task<AuthModel> GetTokenLoginAsync(GetTokenLoginModel model);
        Task<string> AddRoleAsync(AddRoleModel model);
        Task<AuthModel> RefreshTokenAsync(string token);
        Task<bool> RevokeTokenAsync(string token);
        //Task<bool> ChangePasswordAsync(ChangePasswordModel model);
        //Task<string> ForgetPasswordAsync(ForgetPasswordModel model);
        //Task<bool> ResetPasswordAsync(ResetPasswordModel model);
    }
}
