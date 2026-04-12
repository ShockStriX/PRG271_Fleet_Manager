using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet_Manager
{
    internal interface IManageable<T>
    {
        void Add(T item, List<T> list);
        void Remove(int id, List<T> list);
        void DisplayAll(List<T> list);
    }
}
//Interface 1: Defines any object list that can be managed (Add, Remove, Displayed)
