using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BusinessLogic.Dtos;

public partial class ShipmentDto : BaseEntityDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    [DataType(DataType.Text , ErrorMessage = "This field is required")]
    public DateTime ShipmentDate { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    [Range(minimum: 0.1, 100)]
    public float Width { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    [Range(minimum: 0.1, 100)]
    public float Height { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    [Range(minimum: 0.1, 100)]
    public float Weight { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    [Range(minimum: 0.1, 100)]
    public float Length { get; set; }

    public float PackageValue { get; set; }

    public float? ShipmentRate { get; set; }

    public string TrackingNumber { get; set; } = null!;

    public Guid SenderId { get; set; }

    public Guid ReceiverId { get; set; }

}
