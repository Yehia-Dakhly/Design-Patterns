using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Factory.Car_Components.Engines
{
    public class MercedsEngine : IEngine
    {
        public int Horse => 2000;

        public int MaxSpeed { get { return 10000; } }
    }
}
