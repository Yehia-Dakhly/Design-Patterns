using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Factory.Car_Components.Engines
{
    public class AudiEngine : IEngine
    {
        public int Horse => 1022;

        public int MaxSpeed => 1024;
    }
}
