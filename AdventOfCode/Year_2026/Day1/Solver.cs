namespace AdventOfCode.Year_2026.Day1;

public static class Solver
{
    const string InputFile = "Year_2026/inputs/day1_1.txt";

    public static void SolveIt_1stPart()
    {
        var inputRaw = File.ReadAllLines(InputFile);
        var anzDict = new Dictionary<int, int>();
        for (int i = 0; i < inputRaw.Length; i++)
        {
            int.TryParse(inputRaw[i], out int convZahl);
            if (!anzDict.ContainsKey(convZahl)) anzDict.Add(convZahl, 0);
            anzDict[convZahl]++;
        }

        var sortDict = new SortedDictionary<int, List<int>>();
        foreach (var kvp in anzDict)
        {
            if (!sortDict.ContainsKey(kvp.Value)) sortDict.Add(kvp.Value, new List<int>());
            sortDict[kvp.Value].Add(kvp.Key);
        }

        var resultList = sortDict.SelectMany(kvp => kvp.Value).ToArray();
        Console.WriteLine(string.Join(',', resultList));
        foreach (var kvp in sortDict)
        {
            Console.WriteLine($"{kvp.Key}: {string.Join(',', kvp.Value)}");
        }

        long erg = 1;
        for (int i = resultList.Length-3; i < resultList.Length; i++)
        {
            erg*= resultList[i];
        }

        Console.WriteLine("Erg: " + erg);
    }


    public static void SolveIt_2ndPart()
    {
        var inputRaw = File.ReadAllLines(InputFile);
        var anzDict = new Dictionary<int, int>();
        for (int i = 0; i < inputRaw.Length; i++)
        {
            int.TryParse(inputRaw[i], out int convZahl);
            if (!anzDict.ContainsKey(convZahl)) anzDict.Add(convZahl, 0);
            anzDict[convZahl]++;
        }

        var sortDict = new SortedDictionary<int, List<int>>();
        foreach (var kvp in anzDict)
        {
            if (!sortDict.ContainsKey(kvp.Value)) sortDict.Add(kvp.Value, new List<int>());
            sortDict[kvp.Value].Add(kvp.Key);
        }

        var resultList = sortDict.SelectMany(kvp => kvp.Value).ToArray();
        Console.WriteLine(string.Join(',', resultList));
        foreach (var kvp in sortDict)
        {
            Console.WriteLine($"{kvp.Key}: {string.Join(',', kvp.Value)}");
        }

        long erg = 1;
        for (int i = 0; i < 3; i++)
        {
            erg*= resultList[i];
        }

        Console.WriteLine("Erg: " + erg);
        }

    }
