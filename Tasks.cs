/// Static methods solving tasks 1-5 of the lab.
public static class Tasks
{
    // ================= Task 1. List =================

    /// Remove all elements with the given value from the list.
    public static void RemoveAll(List<int> list, int value)
    {
        list.RemoveAll(x => x == value);
    }

    // ================= Task 2. LinkedList =================

    /// Reverse elements between the first and last occurrence of e
    /// (do nothing if e appears less than twice).
    public static void ReverseBetween(LinkedList<int> list, int e)
    {
        LinkedListNode<int>? first = list.Find(e);
        if (first == null)
        {
            return;
        }

        LinkedListNode<int>? last = list.FindLast(e);
        if (last == first)
        {
            return;
        }

        // swap values walking from both ends towards the middle
        LinkedListNode<int>? left = first.Next!;
        LinkedListNode<int>? right = last!.Previous;
        while (left != null && right != null && left != right && left.Previous != right)
        {
            (left.Value, right.Value) = (right.Value, left.Value);

            left = left.Next;
            right = right.Previous;
        }
    }

    // ================= Task 3. HashSet =================

    /// For each movie in the list find out which viewers watched it:
    /// all of them, some of them, or none. Uses HashSet set operations.
    public static void MoviesOf(HashSet<string> movies,
                                Dictionary<string, HashSet<string>> viewersMovies)
    {
        // movies watched by every viewer: start from the full list
        // and intersect with each viewer's set
        var watchedByAll = new HashSet<string>(movies);
        foreach (var viewer in viewersMovies.Values)
        {
            watchedByAll.IntersectWith(viewer);
        }

        // movies watched by at least one viewer: union of all viewer sets
        var watchedBySomeone = new HashSet<string>();
        foreach (var viewer in viewersMovies.Values)
        {
            watchedBySomeone.UnionWith(viewer);
        }

        // movies watched by no one: everything not watched by someone
        var watchedByNone = new HashSet<string>(movies);
        watchedByNone.ExceptWith(watchedBySomeone);

        foreach (string movie in movies)
        {
            if (watchedByAll.Contains(movie))
            {
                Console.WriteLine($"{movie} - watched by all viewers");
            }
            else if (watchedByNone.Contains(movie))
            {
                Console.WriteLine($"{movie} - watched by none");
            }
            else
            {
                // watched by someone but not everyone
                var watchers = from viewer in viewersMovies
                               where viewer.Value.Contains(movie)
                               select viewer.Key;
                Console.WriteLine($"{movie} - watched by some: {string.Join(", ", watchers)}");
            }
        }
    }

    // ================= Task 4. HashSet: text file =================

    /// Print in alphabetical order all voiced consonants that appear in more than one word.
    public static void VoicedConsonants(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"File '{filePath}' not found!");
            return;
        }

        string text = File.ReadAllText(filePath).ToLower();
        char[] separators = { ' ', ',', '.', '!', '?', ';', ':', '\n', '\r', '\t', '-', '—', '(', ')' };
        string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

        HashSet<char> voiced = ['б', 'в', 'г', 'д', 'ж', 'з', 'л', 'м', 'н', 'р'];

        // count in how many different words each consonant appears
        var counts = new Dictionary<char, int>();
        foreach (char c in voiced)
        {
            counts[c] = 0;
        }

        foreach (string word in words)
        {
            var inWord = new HashSet<char>();
            foreach (char c in word)
            {
                if (voiced.Contains(c))
                {
                    inWord.Add(c);
                }
            }
            foreach (char c in inWord)
            {
                counts[c]++;
            }
        }

        var result = from c in counts
                     where c.Value > 1
                     orderby c.Key
                     select c.Key;

        Console.WriteLine($"Voiced consonants in more than one word: {string.Join(" ", result)}");
    }

    /// Fill the text file with some content (so the task can be run).
    public static void FillTextFile(string filePath)
    {
        string[] lines =
        [
            "Роза росла в саду, и роза была красная.",
            "Мальчик нашёл в траве большой гриб.",
            "Вечером в небе зажглись звёзды, а луна светила ярко."
        ];

        File.WriteAllLines(filePath, lines);
        Console.WriteLine($"Text file '{filePath}' filled!");
    }

    // ================= Task 5. Dictionary/SortedList =================

    /// Average number of employees working in one division.
    /// Employees of one division share the same phone prefix (first 5 digits).
    public static double AveragePerDivision(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"File '{filePath}' not found!");
            return 0;
        }

        var divisions = new Dictionary<string, int>();

        foreach (string line in File.ReadAllLines(filePath))
        {
            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 3)
            {
                continue;
            }

            // phone is the last part, e.g. 555-66-77; prefix is everything but last 2 digits
            string phone = parts[^1];
            string prefix = phone[..^2];

            divisions[prefix] = divisions.GetValueOrDefault(prefix) + 1;
        }

        if (divisions.Count == 0)
        {
            return 0;
        }

        double avg = divisions.Values.Average();
        return avg;
    }

    /// Fill the phone file with employee records (so the task can be run).
    public static void FillPhoneFile(string filePath)
    {
        string[] lines =
        [
            "Иванов П.С. 555-66-77",
            "Петров А.В. 555-66-78",
            "Сидоров К.Н. 555-66-79",
            "Козлов Д.М. 333-11-22",
            "Смирнов И.И. 333-11-23",
            "Фёдоров О.Л. 555-66-80"
        ];

        File.WriteAllLines(filePath, lines);
        Console.WriteLine($"Phone file '{filePath}' filled!");
    }
}