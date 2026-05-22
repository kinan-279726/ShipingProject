using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class TbUsersSender : BaseEntity
{
    public Guid UserId { get; set; }

    public string SenderName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public Guid CityId { get; set; }

    public string Address { get; set; } = null!;

    public virtual TbCity City { get; set; } = null!;

    public virtual ICollection<TbShipment> TbShipments { get; set; } = new List<TbShipment>();

    public virtual TbBaseUsers? User { get; set; } 
}
