using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BusinessLogic.Dtos;

public partial class CountryDto : BaseEntityDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string CountryArabicName { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string CountryEnglishName { get; set; } = null!;

}
