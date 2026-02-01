using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Factory.Car_Components.Engines
{
    public class BMWEngine : IEngine
    {
        public int Horse => 100;

        public int MaxSpeed => 12505;
    }
}
