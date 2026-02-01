using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator_DP
{
    internal class WhiteMocha : Decorator
    {
        private readonly Beverage beverage;

        public WhiteMocha(Beverage beverage):base(beverage)
        {
            this.beverage = beverage;
        }
    }
}
