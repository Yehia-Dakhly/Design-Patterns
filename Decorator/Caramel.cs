using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator_DP
{
    public class Caramel : Beverage
    {
        private readonly Beverage beverage;

        public Caramel(Beverage _beverage)
        {
            beverage = _beverage;
        }
        public override string Description => $"{beverage.Description} With Caramel";
        public override decimal Cost => beverage.Cost + 2.7M;
        public override string ToString() => $"{Description}";
    }
}
