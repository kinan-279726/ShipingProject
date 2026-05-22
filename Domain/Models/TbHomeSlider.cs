using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class TbHomeSlider : BaseEntity
{
    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string ImagePath { get; set; } = null!;
}
