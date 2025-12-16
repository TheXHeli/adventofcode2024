using System.Diagnostics;
using System.Drawing;

namespace AdventOfCode.Year_2025.Day10;

public record Aufgabe(int LightConfig, List<int> ButtonEffekte, string Unbekannt);

public static class Solver
{
    const string InputFile = "Year_2025/inputs/day10_1.txt";
    private static string[] _inputRaw;
    private static long _checkCnt;
    private static long _maxReachedTiefe;

    public static void SolveIt_1stPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        var gesCnt = 0l;
        _inputRaw = File.ReadAllLines(InputFile);
        var aufgaben = new List<Aufgabe>();
        foreach (var inputItem in _inputRaw)
        {
            var splitted = inputItem.Split(" ");
            var lightConf = GenerateLightConfigValue(splitted[0]);
            var buttonpressEffektList = new List<int>();
            for (int i = 1; i < splitted.Length - 1; i++)
            {
                buttonpressEffektList.Add(GenerateButtonPressEffektValue(splitted[i], splitted[0].Length - 2));
            }

            aufgaben.Add(new Aufgabe(lightConf, buttonpressEffektList, splitted[^1]));
            //Console.WriteLine("-------");
        }

        _checkCnt = 0;
        _maxReachedTiefe = 0;
        foreach (var aufgabe in aufgaben)
        {
            var erg = false;
            for (int i = 1; i <= 50; i++)
            {
                erg = TryNextButtonsBasedOnCurrentState(0, aufgabe.LightConfig, aufgabe.ButtonEffekte, 0, i);
                if (erg)
                {
                    //Console.WriteLine("Found at: " + i);
                    gesCnt += i;
                    break;
                }
            }

            if (!erg)
            {
                Console.WriteLine("Not found");
                break;
            }

            Console.WriteLine("----");
        }

        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
        Console.WriteLine("CheckCnt: " + _checkCnt);
        Console.WriteLine("MaxReachedTiefe: " + _maxReachedTiefe);
        Console.WriteLine("Erg: " + gesCnt);
    }

    private static bool TryNextButtonsBasedOnCurrentState(int basis, int aufgabeLightConfig,
        List<int> aufgabeButtonEffekte, int tiefe, int maxTiefe)
    {
        _checkCnt++;
        if (tiefe > _maxReachedTiefe) _maxReachedTiefe = tiefe;
        if (tiefe >= maxTiefe) return false;
        for (int p = 0; p < aufgabeButtonEffekte.Count; p++)
        {
            var stateAfterPressing = basis ^ aufgabeButtonEffekte[p];
            if (aufgabeLightConfig == stateAfterPressing)
            {
                //Console.WriteLine("found");
                Console.Write(p + ",");
                return true;
            }

            var erg = TryNextButtonsBasedOnCurrentState(stateAfterPressing, aufgabeLightConfig, aufgabeButtonEffekte,
                tiefe + 1, maxTiefe);
            if (erg)
            {
                Console.Write(p + ",");
                return true;
            }
        }

        return false;
    }

    private static int GenerateButtonPressEffektValue(string inStr, int maxLaenge)
    {
        var retval = 0;
        var splitted = inStr.Split(",");
        foreach (var buttonPos in splitted)
        {
            var pos = int.Parse(buttonPos.Trim('(').Trim(')'));
            retval += 1 << (maxLaenge - pos - 1);
        }

        //Console.WriteLine(retval.ToString("b8"));
        return retval;
    }

    private static int GenerateLightConfigValue(string inStr)
    {
        var retval = 0;
        for (var i = 1; i < inStr.Length - 1; i++)
        {
            var curChar = inStr[i];
            var pow = (inStr.Length - i - 2);
            if (curChar == '#') retval += 1 << (inStr.Length - i - 2);
        }

        //Console.WriteLine(retval.ToString("b8"));
        return retval;
    }

    public static void SolveIt_2ndPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        var gesCnt = 0l;
        //[.##.] (3) (1,3) (2) (2,3) (0,2) (0,1) {3,5,4,7}
        // 3 = x4 + x5
        // 5 = x1 + x5
        // 4 = x2 + x3 + x4
        // 7 = x0 + x1 + x3
        //erster Schritt, dargestellt als Matrix
        // 0 0 0 0 1 1   3
        // 0 1 0 0 0 1   5
        // 0 0 1 1 1 0   4
        // 1 1 0 1 0 0   7
        // korrekt anordnen:
        // 1 1 0 1 0 0   7
        // 0 1 0 0 0 1   5
        // 0 0 1 1 1 0   4
        // 0 0 0 0 1 1   3
        //aus echt Daten 1:
        // 100101001110
        // 100001000110
        // 110111001011
        // 100001010110
        // 010001110011
        // 010000110100
        // 001001000111
        // 001011010100
        // 000011011010
        // 000011001110
        // xxx?x??????? 

        _inputRaw = File.ReadAllLines(InputFile);
        //int[,] _gleichungen;

        foreach (var inputItem in _inputRaw)
        {
            var buttonpressEffektList = new List<List<int>>();
            var splitted = inputItem.Split(" ");
            for (int i = 1; i < splitted.Length - 1; i++)
            {
                buttonpressEffektList.Add(GenerateButtonPressWeightsArray(splitted[i], splitted.Length - 2));
            }

            BuildGleichungsMatrix(buttonpressEffektList, splitted[^1], out var gleichungen);
            PrintGleichungsMatrix(gleichungen);
            var sortedGleichungen = SortMatrixGleichungen(gleichungen);
            Console.WriteLine("----------");
            PrintGleichungsMatrix(sortedGleichungen);

            //var bla = GetColumnsWithOnlyOne1(gleichungen);
            //Console.WriteLine("Cols: " + gleichungen.GetLength(0) + " one 1: " + bla);
            break;
        }

        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
        Console.WriteLine("Erg: " + gesCnt);
    }

    private static int[,] SortMatrixGleichungen(int[,] gleichungen)
    {
        var dimX = gleichungen.GetLength(0);
        var dimY = gleichungen.GetLength(1);
        var yPointer = 0;
        var kopierteZeilen = new List<int>();
        var resultGleichungen = new int[dimX, dimY];
        for (int x = 0; x < dimX; x++)
        {
            if (x >= dimY || yPointer >= dimY) break;
            for (int y = 0; y < dimY; y++)
            {
                if (gleichungen[x, y] != 0)
                {
                    kopierteZeilen.Add(y);
                    for (int xx = 0; xx < dimX; xx++)
                    {
                        resultGleichungen[xx, yPointer] = gleichungen[xx, y];
                        gleichungen[xx, y] = 0;
                    }

                    yPointer++;
                }
            }
        }

        for (int y = 0; y < dimY; y++)
        {
            if (kopierteZeilen.Contains(y)) continue;
            for (int xx = 0; xx < dimX; xx++)
            {
                resultGleichungen[xx, yPointer] = gleichungen[xx, y];
                gleichungen[xx, y] = 0;
            }
            yPointer++;
        }

        return resultGleichungen;
    }

    private static int GetColumnsWithOnlyOne1(int[,] gleichungen)
    {
        var columnsCntWithOnlyOne1 = 0;
        for (var x = 0; x < gleichungen.GetLength(0); x++)
        {
            var oneCnt = 0;
            for (var y = 0; y < gleichungen.GetLength(1); y++)
            {
                if (gleichungen[x, y] == 1) oneCnt++;
            }

            if (oneCnt == 1) columnsCntWithOnlyOne1++;
        }

        return columnsCntWithOnlyOne1;
    }

    private static void PrintGleichungsMatrix(int[,] gleichungen)
    {
        for (int y = 0; y < gleichungen.GetLength(1); y++)
        {
            var newLineStr = "";
            for (int x = 0; x < gleichungen.GetLength(0); x++)
            {
                newLineStr += gleichungen[x, y];
            }

            Console.WriteLine(newLineStr);
        }
    }


    private static void BuildGleichungsMatrix(List<List<int>> buttonpressEffektList, string joltageConfig,
        out int[,] gleichungen)
    {
        var stopstr = "";
        var splitted = joltageConfig.Split(',', StringSplitOptions.RemoveEmptyEntries);
        var listJoltage = splitted.Select(a => int.Parse(a.Trim('{').Trim('}'))).ToList();
        gleichungen = new int[buttonpressEffektList.Count, listJoltage.Count];
        for (var y = 0; y < listJoltage.Count; y++)
        {
            for (var x = 0; x < buttonpressEffektList.Count; x++)
            {
                if (buttonpressEffektList[x].Contains(y)) gleichungen[x, y] = 1;
            }
        }
    }

    private static List<int> GenerateButtonPressWeightsArray(string inStr, int maxLaenge)
    {
        var retval = new List<int>();
        var splitted = inStr.Split(",");
        foreach (var buttonPos in splitted)
        {
            var pos = int.Parse(buttonPos.Trim('(').Trim(')'));
            retval.Add(pos);
        }

        //Console.WriteLine(retval.ToString("b8"));
        return retval;
    }
}