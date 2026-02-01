using Abstract_Factory.Car_Components.Engines;
using Abstract_Factory.Car_Components.Front_Wings;
using Abstract_Factory.Car_Components.Gear_Box;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Factory.Car_Factories
{
    public class ConcreteFactory01 : IFactory
    {
        public IEngine GetEngine()
            => new MercedsEngine();

        public IFrontWing GetFrontWing()
        => new DesginB();

        public IGearBox GetGearBox()
        => new GearBoxX();
    }
}
