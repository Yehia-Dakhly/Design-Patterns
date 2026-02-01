using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Factory.Car_Components.Engines
{
    public interface IEngine
    {
        public int Horse { get; }
        public int MaxSpeed { get; } 
    }
}
