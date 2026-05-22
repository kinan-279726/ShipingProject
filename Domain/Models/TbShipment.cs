using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class TbShipment : BaseEntity
{
    public Guid SenderId { get; set; }

    public Guid ReceiverId { get; set; }

    public DateTime ShipmentDate { get; set; }

    public Guid ShippingTypeId { get; set; }

    public float Width { get; set; }

    public float Height { get; set; }

    public float Weight { get; set; }

    public float Length { get; set; }

    public float PackageValue { get; set; }

    public float? ShipmentRate { get; set; }

    public Guid? PaymentMethodId { get; set; }

    public Guid? UserSubscriptionId { get; set; }

    public string TrackingNumber { get; set; } = null!;

    public Guid? ReferencesId { get; set; }

    public virtual TbPaymentMethod? PaymentMethod { get; set; }

    public virtual TbUsersReceiver Receiver { get; set; } = null!;

    public virtual TbUsersSender Sender { get; set; } = null!;

    public virtual ICollection<TbShipmentStatus> TbShipmentStatuses { get; set; } = new List<TbShipmentStatus>();

    public virtual TbUserSubscription? UserSubscription { get; set; }
}
