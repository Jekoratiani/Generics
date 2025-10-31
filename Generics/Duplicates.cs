using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics
{
    internal class Duplicates<T>
    {
        

        public List<T> DeleteDublicate(T[] items)
        { 
            List<T> list = new List<T>();
            for (int i = 0; i < items.Length; i++)
            {
                if (!list.Contains(items[i])  )
                {
                    list.Add(items[i]);
                }
                    
            }
            return list;
        }


    }
}
