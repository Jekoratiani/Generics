using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics
{
    internal class DeleteOne
    {
        public void Delete<T>(T[] item)
        {
            for (int i = 0; i < item.Length; i++)
            {
                if (i == 1)
                {
                    continue;
                }
                Console.WriteLine(item[i]);
            }
        }







    }
}
