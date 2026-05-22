using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Dtos
{
    public partial class BaseEntityDto
    {
        public Guid Id { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid CreatedBy { get; set; }

    }
}
