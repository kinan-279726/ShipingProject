using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BusinessLogic.Dtos;

public partial class PaymentMethodDto : BaseEntityDto
{
    [StringLength(100)]
    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string MethodArabicName { get; set; } = null!;

    [StringLength(100)]
    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public string MethodEnglishName { get; set; } = null!;

    [Range(0.1 , 100)]
    [Required(AllowEmptyStrings = false, ErrorMessage = "This field is required")]
    public float Commission { get; set; }

}
