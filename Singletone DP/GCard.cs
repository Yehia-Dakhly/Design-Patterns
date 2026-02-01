using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singletone_DP
{
    internal class GCard
    {
        public static GCard GetGCard { get; } = new();
        public int Data { get; set; }
        private GCard() { }
    }
}
