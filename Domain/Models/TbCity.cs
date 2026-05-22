using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class TbCity : BaseEntity
{
    public string CityArabicName { get; set; } = null!;

    public string CityEnglithName { get; set; } = null!;

    public Guid CountryId { get; set; }

    public virtual TbCountry Country { get; set; } = null!;

    public virtual ICollection<TbUsersReceiver> TbUsersReceivers { get; set; } = new List<TbUsersReceiver>();

    public virtual ICollection<TbUsersSender> TbUsersSenders { get; set; } = new List<TbUsersSender>();
}
