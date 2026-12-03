using System.Reflection;

public sealed class Lab4 : ILab
{
    public Action[] AllActions()
    {
        return [Task1,
                Task2,
                Task3,
                Task4,
                Task5,
                Task6,
                Task7];
    }

    // ================= Tasks 1-5 =================

    [MenuTitle("List: remove all elements E")]
    public void Task1()
    {
        List<int> list = ReadList("Enter list elements (space separated): ");

        Console.Write("Enter value to remove: ");
        int e;
        while (!int.TryParse(Console.ReadLine(), out e))
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }

        Tasks.RemoveAll(list, e);

        Console.WriteLine($"Your list: {string.Join(" ", list)}");
    }

    [MenuTitle("LinkedList: reverse between first and last E")]
    public void Task2()
    {
        List<int> source = ReadList("Enter list elements (space separated): ");

        Console.Write("Enter element E: ");
        int e;
        while (!int.TryParse(Console.ReadLine(), out e))
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }

        LinkedList<int> list = new(source);
        Tasks.ReverseBetween(list, e);

        Console.WriteLine($"Your list: {string.Join(" ", list)}");
    }

    [MenuTitle("HashSet: movie preferences")]
    public void Task3()
    {
        HashSet<string> movies = ["Golden Brown", "Soul Kitchen", "Долгая счастливая жизнь", "Мусорный ветер", "Во время дождя", "Never More"];

        var viewers = new Dictionary<string, HashSet<string>>
        {
            ["Комаров П."]  = new(["Golden Brown", "Мусорный ветер"]),
            ["Камаров Д."]  = new(["Долгая счастливая жизнь", "Во время дождя"]),
            ["Иванов И."]   = new(["Мусорный ветер", "Во время дождя", "Soul Kitchen"]),
        };

        Tasks.MoviesOf(movies, viewers);
    }

    [MenuTitle("HashSet: voiced consonants")]
    public void Task4()
    {
        string filePath = "text.txt";
        Tasks.FillTextFile(filePath);
        Tasks.VoicedConsonants(filePath);
    }

    [MenuTitle("Dictionary/SortedList: average per division")]
    public void Task5()
    {
        string filePath = "phones.txt";
        Tasks.FillPhoneFile(filePath);

        double avg = Tasks.AveragePerDivision(filePath);
        Console.WriteLine($"Average employees per division: {avg:F2}");
    }

    // ================= Tasks 6-7 =================

    [MenuTitle("LineSegment: number in segment")]
    public void Task6()
    {
        LineSegment s = ReadSegment();

        Console.Write("Enter a number to check: ");
        double value;
        while (!double.TryParse(Console.ReadLine(), out value))
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }

        Console.WriteLine($"{value} in {s}: {s.Contains(value)}");
    }

    [MenuTitle("LineSegment: operator overloads")]
    public void Task7()
    {
        LineSegment s = ReadSegment();

        Console.WriteLine($"Segment: {s}");
        Console.WriteLine($"Length (!): {!s}");
        Console.WriteLine($"int part of X (explicit): {(int)s}");
        Console.WriteLine($"Y (implicit): {(double)s}");

        LineSegment shifted = ++s;
        Console.WriteLine($"After ++: {shifted}");

        LineSegment plus = s + 5;
        Console.WriteLine($"s + 5: {plus}");
        Console.WriteLine($"7 + s: {7 + s}");

        int check = 3;
        Console.WriteLine($"Is {check} inside segment (s < 3)? {s < check}");
        Console.WriteLine($"Is {check} outside segment (s > 3)? {s > check}");
    }

    // ================= Helpers =================

    private static List<int> ReadList(string prompt)
    {
        Console.Write(prompt);
        string input = Console.ReadLine() ?? string.Empty;

        return input
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToList();
    }

    private static LineSegment ReadSegment()
    {
        Console.Write("Enter x coordinate: ");
        double x;
        while (!double.TryParse(Console.ReadLine(), out x))
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }

        Console.Write("Enter y coordinate: ");
        double y;
        while (!double.TryParse(Console.ReadLine(), out y))
        {
            Console.WriteLine("Incorrect input! Please try again!");
        }

        return new LineSegment(x, y);
    }
}