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
    public class ConcreteFactory02 : IFactory
    {
        public IEngine GetEngine()
        => new BMWEngine();

        public IFrontWing GetFrontWing()
        => new DesignA();

        public IGearBox GetGearBox()
        => new GearBoxY();
    }
}
