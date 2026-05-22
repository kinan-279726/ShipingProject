using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class TbCountry : BaseEntity
{
    public string CountryArabicName { get; set; } = null!;

    public string CountryEnglishName { get; set; } = null!;

    public virtual ICollection<TbCity> TbCities { get; set; } = new List<TbCity>();
}
