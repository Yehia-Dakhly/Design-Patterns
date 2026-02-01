using Abstract_Factory.Car_Components.Engines;
using Abstract_Factory.Car_Components.Front_Wings;
using Abstract_Factory.Car_Components.Gear_Box;
using Abstract_Factory.Car_Factories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Factory
{
    internal class F1CarClient
    {
        private IFactory _factory;
        private IEngine _engine = null!;
        private IGearBox _gearBox = null!;
        private IFrontWing _frontWing = null!;
        public F1CarClient(IFactory factory)
        {
            _factory = factory;
        }
        public void Assemble ()
        {
            _engine = _factory.GetEngine();
            _gearBox = _factory.GetGearBox();
            _frontWing = _factory.GetFrontWing();
        }
    }
}
