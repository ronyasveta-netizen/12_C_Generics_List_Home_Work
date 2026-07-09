using System;
using System.Collections.Generic;
using System.Text;

namespace _12_C_Generics_List_Home_Work
{
    interface IMyCollection<T>
    {
        int Count { get; }                  // фактична кількість елементів
        int Capacity { get; }               // розмір буфера
        void Clear();                       // очищистка елементів (факт к-сть призначити 0)
        bool Contains(T item);              // чи містить елемент
        bool Remove(T item);                // видалення елемента за значенням (поверне вдалося \ не вдалося) 
        void Add(T element);                // додавання елемента 
        void RemoveAt(int index);           // видалення за індексом
        void Insert(int index, T element);  // вставка за індексом
    }
}
