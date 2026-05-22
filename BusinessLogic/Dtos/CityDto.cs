using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BusinessLogic.Dtos;

public partial class CityDto : BaseEntityDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string CityArabicName { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string CityEnglithName { get; set; } = null!;

    public Guid CountryId { get; set; }

}
