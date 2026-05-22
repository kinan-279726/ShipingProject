using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BusinessLogic.Dtos;

public partial class HomeSliderDto : BaseEntityDto
{
    [StringLength(100)]
    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string Title { get; set; } = null!;

    [StringLength(500)]
    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string Description { get; set; } = null!;

    [StringLength(100)]
    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string ImagePath { get; set; } = null!;
}
