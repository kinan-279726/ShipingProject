using System;
using System.Collections.Generic;

namespace BusinessLogic.Dtos;

public partial class CarrierDto : BaseEntityDto
{
    public Guid UserId { get; set; }
}
