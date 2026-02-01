using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Factory.Car_Components.Gear_Box
{
    public interface IGearBox
    {
        public int ShiftNumber { get; }
        public bool IsAutomatic { get; }
    }
}
