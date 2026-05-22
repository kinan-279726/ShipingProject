using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BusinessLogic.Dtos;

public partial class UsersDto : BaseEntityDto
{
    [Required]
    public string Email { get; set; }

    [Required ]
    [MinLength(6)]
    public string Password{ get; set; }
    [Compare("Password", ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; }

    public string ? ReturnUrl { get; set; }
}