using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Dtos
{
    public class RefreshTokensDto
    {
        public string Token { get; set; }

        public Guid UserId { get; set; }

        public DateTime Expires { get; set; }

        public int CurrentStatu {  get; set; }
    }
}
