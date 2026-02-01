using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategey_DP
{
    public abstract class Duck
    {
        public abstract void Display();
        public void Swim()
        {
            Console.WriteLine("I'm Swimming!");
        }
        public void Fly()
        {
            Console.WriteLine("I'm Flying");
        }
        public void Quck()
        {
            Console.WriteLine("Quck Quck Quck...!");
            Console.Beep(430, 1020);
        }
    }
}
