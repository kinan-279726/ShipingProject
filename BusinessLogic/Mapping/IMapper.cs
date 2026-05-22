using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Mapping
{
    public interface IMapper
    {
        public TDestination Map<Tsource, TDestination>();
    }
}
