#region MyRegion
//using System;
//using System.Collections.Generic;
//using System.Linq;

//class Program
//{
//    static void Main()
//    {
//        List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

//        // 1 & 2
//        Console.WriteLine("Count: " + grades.Count);
//        Console.WriteLine("First: " + grades.First());
//        Console.WriteLine("Last: " + grades.Last());

//        // 3
//        grades.Sort();
//        Console.WriteLine("Sorted: " + string.Join(", ", grades));

//        // 4
//        Console.WriteLine("First > 90: " + grades.FirstOrDefault(g => g > 90));

//        // 5
//        var below75 = grades.Where(g => g < 75);
//        Console.WriteLine("Below 75: " + string.Join(", ", below75));

//        // 6
//        grades.RemoveAll(g => g < 75);
//        Console.WriteLine("After removing failing: " + string.Join(", ", grades));

//        // 7
//        Console.WriteLine("Contains 100? " + grades.Contains(100));

//        // 8
//        var gradeStrings = grades.Select(g => $"Grade: {g}");
//        Console.WriteLine(string.Join(", ", gradeStrings));
//    }
//}

#endregion



#region MyRegion

//using System;
//using System.Collections.Generic;

//class Program
//{
//    static void Main()
//    {
//        SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>
//        {
//            {500, "Ahmed"},
//            {200, "Sara"},
//            {800, "Ali"},
//            {350, "Mona"}
//        };

//        // 2
//        foreach (var item in leaderboard)
//            Console.WriteLine($"{item.Key} : {item.Value}");

//        // 3
//        var first = leaderboard.First();
//        Console.WriteLine($"First: {first.Key} - {first.Value}");

//        // 4
//        Console.WriteLine("Contains 500? " + leaderboard.ContainsKey(500));

//        // 5
//        if (leaderboard.TryGetValue(999, out string player))
//            Console.WriteLine(player);
//        else
//            Console.WriteLine("Score 999 not found");

//        // 6
//        leaderboard.Remove(200);

//        Console.WriteLine("After removal:");
//        foreach (var item in leaderboard)
//            Console.WriteLine($"{item.Key} : {item.Value}");
//    }
//}
#endregion




#region MyRegion
//using System;
//using System.Collections.Generic;

//class Program
//{
//    static void Main()
//    {
//        Dictionary<string, string> phoneBook = new Dictionary<string, string>
//        {
//            {"Ahmed", "123"},
//            {"Sara", "456"},
//            {"Ali", "789"},
//            {"Mona", "000"}
//        };

//        // 2
//        phoneBook["Omar"] = "111";

//        // 3
//        try
//        {
//            phoneBook.Add("Ahmed", "999");
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine(ex.Message);
//        }

//        // 4
//        bool added = phoneBook.TryAdd("Sara", "222");
//        Console.WriteLine("Added? " + added);

//        // 5
//        if (phoneBook.TryGetValue("Khaled", out string num))
//            Console.WriteLine(num);
//        else
//            Console.WriteLine("Not found");

//        // 6
//        Console.WriteLine(phoneBook.GetValueOrDefault("Khaled", "Not Found"));

//        // 7
//        Console.WriteLine("Keys: " + string.Join(", ", phoneBook.Keys));
//        Console.WriteLine("Values: " + string.Join(", ", phoneBook.Values));
//    }
//}
#endregion

#region MyRegion
//using System;
//using System.Collections.Generic;

//class Program
//{
//    static void Main()
//    {
//        HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
//        {
//            "ahmed@test.com",
//            "AHMED@test.com",
//            "sara@test.com",
//            "Sara@Test.com"
//        };

//        // 3
//        Console.WriteLine("Count: " + emails.Count);

//        // 4
//        HashSet<int> A = new HashSet<int> { 1, 2, 3, 4, 5 };
//        HashSet<int> B = new HashSet<int> { 4, 5, 6, 7, 8 };

//        // 5
//        var union = new HashSet<int>(A);
//        union.UnionWith(B);

//        var intersect = new HashSet<int>(A);
//        intersect.IntersectWith(B);

//        var except = new HashSet<int>(A);
//        except.ExceptWith(B);

//        Console.WriteLine("Union: " + string.Join(", ", union));
//        Console.WriteLine("Intersect: " + string.Join(", ", intersect));
//        Console.WriteLine("Except: " + string.Join(", ", except));

//        // 6
//        Console.WriteLine(new HashSet<int> { 1, 2 }.IsSubsetOf(A));
//    }
//}
#endregion


#region MyRegion
//using System;
//using System.Collections.Generic;

//class Program
//{
//    static void Main()
//    {
//        Queue<string> queue = new Queue<string>();

//        queue.Enqueue("Report.pdf");
//        queue.Enqueue("Invoice.pdf");
//        queue.Enqueue("Letter.docx");
//        queue.Enqueue("Resume.pdf");
//        queue.Enqueue("Photo.jpg");

//        // 1
//        Console.WriteLine("Count: " + queue.Count);
//        Console.WriteLine(string.Join(", ", queue));

//        // 2
//        Console.WriteLine("Next: " + queue.Peek());

//        // 3
//        while (queue.Count > 0)
//        {
//            Console.WriteLine("Printing: " + queue.Dequeue());
//        }

//        // 4
//        bool success = queue.TryDequeue(out string result);
//        Console.WriteLine("TryDequeue success? " + success);
//    }
//}
#endregion


#region MyRegion
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Stack<string> history = new Stack<string>();

        history.Push("google.com");
        history.Push("github.com");
        history.Push("stackoverflow.com");
        history.Push("youtube.com");
        history.Push("claude.ai");

        // 2
        Console.WriteLine("Current: " + history.Peek());

        // 3
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("Leaving: " + history.Pop());
        }

        // 4
        Console.WriteLine("Now at: " + history.Peek());

        // 5
        history.Clear();
        bool success = history.TryPop(out string page);
        Console.WriteLine("TryPop success? " + success);
    }
}
#endregion