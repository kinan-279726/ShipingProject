using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class TbShipmentType : BaseEntity
{
    public string TypeArabicName { get; set; } = null!;

    public string TypeEnglishName { get; set; } = null!;

    public float ShippingFactor { get; set; }
}
