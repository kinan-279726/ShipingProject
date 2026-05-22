using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class TbSetting : BaseEntity
{
    public float KiloMeterPrice { get; set; }

    public float KilooGramPrice { get; set; }

    public string WebSiteName { get; set; } = null!;

    public string LogoPath { get; set; } = null!;

    public string InsatgrLink { get; set; } = null!;

    public string FaceBookLink { get; set; } = null!;

    public string LinkedInLink { get; set; } = null!;

    public string TheardLink { get; set; } = null!;

    public string Xlink { get; set; } = null!;

    public string FaxNumber { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;
}
