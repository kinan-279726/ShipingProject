using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class TbUserSubscription : BaseEntity
{

    public Guid UserId { get; set; }

    public Guid PackageId { get; set; }

    public DateTime SubscriptionDate { get; set; }

    public virtual TbSubscriptionPackage Package { get; set; } = null!;

    public virtual ICollection<TbShipment> TbShipments { get; set; } = new List<TbShipment>();

    public virtual TbBaseUsers? User { get; set; } 
}
