using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategey_DP.WithDP
{
    public abstract class Duck
    {
        // 1. Composition is way better than Inheritance
        // 2. Develop Againstt Abstraction "IFlyBehaviour" Not Concrete Implementaion (NoFly, NormalSpeedFly)
        public IFlyBehaviour FlyBehaviour { get; set; }
        public IQuckBehaviour QuckBehaviour { get; set; }
        protected Duck(IFlyBehaviour flyBehaviour, IQuckBehaviour quckBehaviour)
        {
            FlyBehaviour = flyBehaviour;
            QuckBehaviour = quckBehaviour;
        }
        // 3. Delegation
        public void Fly(Action FlyAction)
        {
            //FlyBehaviour.PerformFly();
            FlyAction.Invoke();
        }
        public abstract void Display();
        public void Quck()
        {
            QuckBehaviour.PerformQuck(); 
        }
        public void Swim()
        {
            Console.WriteLine("I'm Swimming");
        }
    }
}
