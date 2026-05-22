using System;
using System.Collections.Generic;

namespace BusinessLogic.Dtos;

public partial class UserSubscriptionDto : BaseEntityDto
{
    public DateTime SubscriptionDate { get; set; }
}
