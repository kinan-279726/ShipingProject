using System;
using System.Collections.Generic;

namespace BusinessLogic.Dtos;

public partial class ShipmentStatusDto : BaseEntityDto
{
    public Guid ShipmentId { get; set; }

    public int Status { get; set; }

    public string Notes { get; set; } = null!;

    public Guid CarrierId { get; set; }
}
