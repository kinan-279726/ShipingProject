using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class TbPaymentMethod : BaseEntity
{
    public string MethodArabicName { get; set; } = null!;

    public string MethodEnglishName { get; set; } = null!;

    public float Commission { get; set; }

    public virtual ICollection<TbShipment> TbShipments { get; set; } = new List<TbShipment>();
}
