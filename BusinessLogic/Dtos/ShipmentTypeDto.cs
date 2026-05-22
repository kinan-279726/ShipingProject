using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BusinessLogic.Dtos;

public partial class ShipmentTypeDto : BaseEntityDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string TypeArabicName { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string TypeEnglishName { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    [Range(0, 100, ErrorMessage = "This field is required")]
    public float ShippingFactor { get; set; }
}
