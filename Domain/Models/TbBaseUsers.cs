using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public partial class TbBaseUsers : IdentityUser<Guid>
    {
        public string FullName { get; set; } = string.Empty;
        public virtual ICollection<TbCarrier>? Carrier { get; set; }
        public virtual ICollection<TbUserSubscription>? UserSubscription { get; set; }
        public virtual ICollection< TbUsersSender>? UsersSender { get; set; }
        public virtual ICollection< TbUsersReceiver>? UsersReceiver { get; set; }

    }
}
