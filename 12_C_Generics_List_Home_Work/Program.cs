using _12_C_Generics_List_Home_Work;
using System.Text;

internal class Program
{
    static void Print(MyList<int> li, string text = "")
    {
        Console.WriteLine(text);
        foreach (var item in li)
            Console.Write($"{item, 10} ");
        Console.WriteLine();
    }
    private static void Main(string[] args)
    {
        Console.WriteLine();
        Console.OutputEncoding = Encoding.Unicode;
        Console.InputEncoding = Encoding.Unicode;
        string s = "\U0001F531";
        string s2 = "\U00002708";
        Console.WriteLine("    " + s + " " + s2);
        Console.WriteLine(" welcome to test\n");

        MyList<int> li = new MyList<int>();

        Console.WriteLine("=== Add ===");
        li.Add(10);
        li.Add(20);
        li.Add(30);
        li.Add(10);
        li.Add(20);
        li.Add(40);
        li.Add(50);

        Print(li, "Після Add:");

        Console.WriteLine("\n=== Insert ===");
        li.Insert(1, 99);
        Print(li, "Після Insert(1, 99):");

        Console.WriteLine("\n=== RemoveAt ===");
        li.RemoveAt(0);
        Print(li, "Після RemoveAt(0):");

        Console.WriteLine("\n=== Remove ===");
        li.Remove(20);
        Print(li, "Після Remove(20):");

        Console.WriteLine("\n=== Contains ===");
        Console.WriteLine($"Contains(99): {li.Contains(99)}");
        Console.WriteLine($"Contains(777): {li.Contains(777)}");

        Print(li);

        Console.WriteLine("\n=== IndexOf ===");
        Console.WriteLine($"IndexOf(99): {li.IndexOf(99)}");
        Console.WriteLine($"IndexOf(777): {li.IndexOf(777)}");

        Console.WriteLine("\n=== LastIndexOf ===");
        Console.WriteLine($"LastIndexOf(20): {li.LastIndexOf(20)}");

        Print(li);

        Console.WriteLine("\n=== Find ===");
        int? firstGreaterThan25 = li.Find(x => x > 25);
        Console.WriteLine($"Find(x > 25): {firstGreaterThan25}");

        int? firstGreaterThan500 = li.Find(x => x > 500);
        Console.WriteLine($"Find(x > 500): {firstGreaterThan500}");

        Console.WriteLine("\n=== FindAllList ===");
        Console.Write("FindAllList(x > 15): ");
        foreach (var item in li.FindAllList(x => x > 15))
            Console.Write($"{item,10} ");
        Console.WriteLine();

        Console.WriteLine("\n=== FindAll ===");
        Console.Write("FindAll(x > 15): ");
        foreach (var item in li.FindAll(x => x > 15))
            Console.Write($"{item, 10} ");
        Console.WriteLine();

        Console.WriteLine("\n=== GetReverse ===");
        Console.Write("Reverse: ");
        foreach (var item in li.GetReverse())
            Console.Write($"{item, 10} ");
        Console.WriteLine();

        Console.WriteLine("\n=== foreach через IEnumerable<T> ===");
        foreach (var item in li)
            Console.Write($"{item, 10} ");
        Console.WriteLine();

        Console.WriteLine("\n=== Clear ===");
        li.Clear();
        Print(li, $"Після Clear Count: {li.Count} Capacity: {li.Capacity} :");
        
    }
}