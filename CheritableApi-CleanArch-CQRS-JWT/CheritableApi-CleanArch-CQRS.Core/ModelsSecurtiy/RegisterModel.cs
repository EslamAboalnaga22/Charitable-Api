using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CheritableApi_CleanArch_CQRS_JWT.Core.ModelsSecurtiy
{
    public class RegisterModel
    {
        //[Required, StringLength(100)]
        //public string FirstName { get; set; } = string.Empty;

        //[Required, StringLength(100)]
        //public string LastName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string UserName { get; set; } = string.Empty;

        [Required, StringLength(128)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(256)]
        public string Password { get; set; } = string.Empty;

        [Required, StringLength(256)]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = string.Empty;

    }
}
