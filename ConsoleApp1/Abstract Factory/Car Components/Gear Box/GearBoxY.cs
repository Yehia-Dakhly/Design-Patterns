using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Factory.Car_Components.Gear_Box
{
    public class GearBoxY : IGearBox
    {
        public int ShiftNumber => 12;

        public bool IsAutomatic => true;
    }
}
