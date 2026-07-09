using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace _12_C_Generics_List_Home_Work
{
    class MyList<T> : IMyList<T>, IMyCollection<T>, IEnumerable<T>
    {
        private T[] list;
        private const int DefaultCapacity = 5;
        private int count = 0;

        public int Count => count;                    // фактична кількість елементів
        public int Capacity => list.Length;           // розмір буфера

        public MyList(int capacity = DefaultCapacity) // конструктор 
        {
            if (capacity < 0) capacity = DefaultCapacity;
            list = new T[capacity];
        }

        // ----------- перевантаження доступу за індексом і читаєм і пишем  --------//
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= count)
                    throw new IndexOutOfRangeException();
                return list[index];
            }
            set
            {
                if (index < 0 || index >= count)
                    throw new IndexOutOfRangeException();
                list[index] = value;
            }
        }

         
        public void Add(T element)                            // додаєм в кінець
        {
            IncreaseCapacity();
            list[count++] = element;
        }

        public void Clear() => count = 0;                    // чистимо 

        public bool Contains(T item) => IndexOf(item) != -1; // чи містить елемент

        public int IndexOf(T item)                          // індекс за значенням  першого водження (-1 якщо не знайдено)
        {
            for (int i = 0; i < count; i++)
                if (Equals(list[i], item))
                    return i;
            return -1;
        }

        public bool Remove(T item)                          // видаляє елемент за значенням
        {
            int index = IndexOf(item);
            if (index == -1) return false;
            RemoveAt(index);
            return true;
        }

        public void RemoveAt(int index)                   // видаляє елемент за індексом
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException();

            for (int i = index; i < count - 1; i++)
                list[i] = list[i + 1];

            count--;
        }

        public void Insert(int index, T element)            // вставка значення у задану позицію
        {
            if (index < 0 || index > count)
                throw new IndexOutOfRangeException();

            IncreaseCapacity();

            for (int i = count; i > index; i--)
                list[i] = list[i - 1];

            list[index] = element;
            count++;
        }

        // Крім того ..................
        public int LastIndexOf(T item)
        {
            for (int i = count - 1; i >= 0; i--)
                if (Equals(list[i], item))
                    return i;
            return -1;
        }

        public List<T> FindAllList(Predicate<T> match) // буде повільніше ніж те що внизу 
        {
            List<T> result = new List<T>();
            for (int i = 0; i < count; i++)
                if (match(list[i]))
                    result.Add(list[i]);
            return result;
        }

        public IEnumerable<T> FindAll(Predicate<T> match) // через IEnumerable<T> не треба створювати новий ліст
        {
            for (int i = 0; i < count; i++)
                if (match(list[i]))
                    yield return list[i];  // по одному всі що задовільняють умову предикату
        }

        public T? Find(Predicate<T> match)
        {
            for (int i = 0; i < count; i++)
                if (match(list[i]))
                    return list[i];  // знайшли першу і досить 
            //return default(T); // переписав як компілятор пропонує 
            return default;    // малоб повертати null    
        }

       

        private void IncreaseCapacity() // розширення масиву при заповненні (допоміжна)
        {
            if (count == Capacity)
                Array.Resize(ref list, Capacity + 5);
        }

        // ----------  Enumerator ------- //
        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < count; i++)
                yield return list[i];
        }
        public IEnumerable<T> GetReverse()
        {
            for (int i = count - 1; i >= 0; i--)
                yield return list[i];
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
