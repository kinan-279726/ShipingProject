using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class TbShipmentStatus : BaseEntity
{
    public Guid ShipmentId { get; set; }

    public int Status { get; set; }

    public string Notes { get; set; } = null!;

    public Guid CarrierId { get; set; }

    public virtual TbShipment Shipment { get; set; } = null!;
}
