using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer_Design_Pattren
{
    internal class Subscriber : IObserver
    {
        private string name;
        public Subscriber(string name)
        {
            this.name = name;
        }
        public void Update(string video)
        {
            Console.WriteLine(name + " has been notified of a new video: " + video);
        }
    }
    
    }

