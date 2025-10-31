using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics
{
    internal class Pair<T1,T2>
    {
        public T1 Name {  get; set; }
        public T2 Age { get; set; }


        public void Myinfo()
        {
            Console.WriteLine($"{Name} , {Age}");
        }

    }
}
