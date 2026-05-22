using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class TbRefreshTokens : BaseEntity
    {
        public string  Token {  get; set; }
        
        public Guid UserId { get; set; }

        public DateTime Expires {  get; set; }

        public TbBaseUsers TbBaseUsers { get; set; }
    }
}
