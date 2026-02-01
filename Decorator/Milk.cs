using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator_DP
{
    // Decorator
    public class Milk : Beverage
    {
        private readonly Beverage beverage; // Composition

        public Milk(Beverage _beverage)
        {
            beverage = _beverage;
        }
        public override string Description => $"{beverage.Description} With Milk";
        public override decimal Cost => beverage.Cost + 2.3M;
        public override string ToString() => $"{Description}";
    }
}
