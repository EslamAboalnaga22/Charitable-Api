using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CheritableApi_CleanArch_CQRS_JWT.Core.ModelsSecurtiy
{
    public class ChangePasswordModel
    {
        public string UserName { get; set; } = string.Empty;
        [DataType(DataType.Password)]
        public string OldPassword { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare("NewPassword")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}
