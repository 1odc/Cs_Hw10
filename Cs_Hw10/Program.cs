using System;
using System.Collections.Generic;
using System.Linq;
using Cs_Hw10;
Example1();
Example2();
Example3();
Example4();
Example5();
Example6();

void Example1()
{
    Console.WriteLine("Task-1");

    Func<string, (int r, int g, int b)> rainbowRGB = delegate (string color)
    {
        return color.ToLower() switch
        {
            "red" => (255, 0, 0),
            "orange" => (255, 165, 0),
            "yellow" => (255, 255, 0),
            "green" => (0, 255, 0),
            "blue" => (0, 0, 255),
            "indigo" => (75, 0, 130),
            "violet" => (238, 130, 238),
            _ => (0, 0, 0)
        };
    };

    var rgb = rainbowRGB("green");
    Console.WriteLine($"{rgb.r}, {rgb.g}, {rgb.b}");
}

void Example2()
{
    Console.WriteLine("Task-2");

    Backpack bag = new Backpack(10);

    bag.OnAdd += delegate (Item item)
    {
        Console.WriteLine($"Added: {item.Name}");
    };

    bag.Add(new Item("Book", 3));
    bag.Add(new Item("Laptop", 5));
}

void Example3()
{
    Console.WriteLine("Task-3");

    int[] arr = { 7, 14, 3, 8, 21, 1 };

    Func<int[], int> count = a => a.Count(x => x % 7 == 0);

    Console.WriteLine(count(arr));
}

void Example4()
{
    Console.WriteLine("Task-4");

    int[] arr = { -1, 2, 3, -5, 10, -7 };

    Func<int[], int> positiveCount = a => a.Count(x => x > 0);

    Console.WriteLine(positiveCount(arr));
}

void Example5()
{
    Console.WriteLine("Task-5");

    int[] arr = { -1, -2, 3, -2, 4, -1, -3 };

    Func<int[], IEnumerable<int>> uniqueNegative =
        a => a.Where(x => x < 0 && a.Count(y => y == x) == 1);

    foreach (var n in uniqueNegative(arr))
        Console.WriteLine(n);
}

void Example6()
{
    Console.WriteLine("Task-6");

    string text = "hello world, this is c# world";

    Func<string, string, bool> containsWord =
        (t, word) => t.Contains(word);

    Console.WriteLine(containsWord(text, "world"));
}