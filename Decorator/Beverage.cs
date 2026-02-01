using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator_DP
{
    // Absract Component
    public abstract class Beverage
    {
        public virtual string Description { get; set; } = null!;
        public virtual decimal Cost { get; set; }
        public override string ToString()
            => $"Description: {Description}\nCost{Cost:c}";
        
    }
}
