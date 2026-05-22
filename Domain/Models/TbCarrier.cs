using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class TbCarrier : BaseEntity
{
    public Guid UserId { get; set; }

    public virtual TbBaseUsers? User { get; set; }

}
