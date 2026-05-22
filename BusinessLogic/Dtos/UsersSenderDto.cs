using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BusinessLogic.Dtos;

public partial class UsersSenderDto : BaseEntityDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string SenderName { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string PhoneNumber { get; set; } = null!;

    [Required]
    public Guid CityId { get; set; }

    public Guid UserId { get; set; }

    public string Address { get; set; } = null!;

}
