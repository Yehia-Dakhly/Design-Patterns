using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Factory.Car_Components.Gear_Box
{
    public class GearBoxZ : IGearBox
    {
        public int ShiftNumber => 1;

        public bool IsAutomatic => true;
    }
}
