using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BusinessLogic.Dtos;

public partial class SettingDto : BaseEntityDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    [Range(minimum:0.1 ,100)]
    public float KiloMeterPrice { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    [Range(minimum: 0.1, 100)]
    public float KilooGramPrice { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string WebSiteName { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string LogoPath { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string InsatgrLink { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string FaceBookLink { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string LinkedInLink { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string TheardLink { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string Xlink { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string FaxNumber { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string PhoneNumber { get; set; } = null!;
}
