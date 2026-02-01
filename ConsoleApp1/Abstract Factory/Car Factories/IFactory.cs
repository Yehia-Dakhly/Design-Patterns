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
    public interface IFactory
    {
        IEngine GetEngine();
        IGearBox GetGearBox();
        IFrontWing GetFrontWing();
    }
}
