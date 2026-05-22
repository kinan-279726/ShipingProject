using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BusinessLogic.Dtos;

public partial class SubscriptionPackageDto : BaseEntityDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string PackageName { get; set; } = null!;

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    [Range(0, 100)]
    public int ShipmentCount { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    [Range(0, 1000)]
    public float NumberOfKiloMeters { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    [Range(0, int.MaxValue)]
    public float TotalWeight { get; set; }

}
