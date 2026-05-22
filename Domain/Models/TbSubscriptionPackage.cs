using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class TbSubscriptionPackage : BaseEntity
{
    public string PackageName { get; set; } = null!;

    public int ShipmentCount { get; set; }

    public float NumberOfKiloMeters { get; set; }

    public float TotalWeight { get; set; }

    public virtual ICollection<TbUserSubscription> TbUserSubscriptions { get; set; } = new List<TbUserSubscription>();
}
