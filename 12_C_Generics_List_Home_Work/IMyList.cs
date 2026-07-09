using System;
using System.Collections.Generic;
using System.Text;

namespace _12_C_Generics_List_Home_Work
{
    interface IMyList<T>
    {
        T this[int index] { get; set; }     // перевантаження доступу за індексм
        int IndexOf(T item);                // індекс за значенням (-1 якщо не знайдено)
        void Insert(int index, T item);     // вставка за індексом
        void RemoveAt(int index);           // видалення за індексом
    }
}
