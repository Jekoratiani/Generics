using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics
{
    internal class StringClass:IDisplay<string>
    {
        public void Display(string word)
        {
            Console.WriteLine(word);
        }
    }
}
