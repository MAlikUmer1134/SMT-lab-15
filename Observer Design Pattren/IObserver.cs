using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer_Design_Pattren
{
    internal interface IObserver
    {
        void Update(string video);
    }
}
