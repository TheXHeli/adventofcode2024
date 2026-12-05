using System.Diagnostics;
using System.Dynamic;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace AdventOfCode.Year_2026.Day5;

enum InstuctionTyp
{
    Append,
    Multiply,
    Divide,
    Replace,
    ToOct,
    RemoveRightValue
}

public static class Solver
{
    const string InputFile = "Year_2026/inputs/day5_1.txt";
    private static string[] _inputRaw;
    private static List<long> _globErgList = [];

    public static void SolveIt_1stPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long gesCnt = 0;
        _inputRaw = File.ReadAllLines(InputFile);
        var inst = ParseInstructions(_inputRaw[0]);
        TryGettingAllNumbers(inst, 0, 0);

        foreach (var instItem in _globErgList)
        {
            gesCnt += instItem;
        }

        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
        Console.WriteLine("Erg: " + gesCnt);
    }

    public static void SolveIt_2ndPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long gesCnt = 0;
        _inputRaw = File.ReadAllLines(InputFile);
        var inst = ParseInstructions(_inputRaw[0]);
        TryGettingAllNumbers(inst, 0, 0);

        foreach (var instItem in _globErgList)
        {
            gesCnt += instItem;
        }

        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
        Console.WriteLine("Erg: " + gesCnt);
    }

    private static void TryGettingAllNumbers(List<(InstuctionTyp, int, int)> inst, long aktZahl, int tiefe)
    {
        if (aktZahl >= 10000)
        {
            return;
        }
        if (!_globErgList.Contains(aktZahl))
        {
            _globErgList.Add(aktZahl);
        }
        else
        {
            return;
        }

        for (int i = 0; i < inst.Count; i++)
        {
            var neueZahl = CalcNeueZahl(aktZahl, inst[i]);
            TryGettingAllNumbers(inst, neueZahl, tiefe + 1);
        }
    }
    private static long CalcNeueZahl(long aktZahl, (InstuctionTyp, int, int) inst)
    {
        switch (inst.Item1)
        {
            case InstuctionTyp.Append:
                if (aktZahl == 0) return inst.Item2;
                return aktZahl * 10 + inst.Item2;
            case InstuctionTyp.Multiply:
                return aktZahl * inst.Item2;
            case InstuctionTyp.Divide:
                return (long)Math.Floor(aktZahl / (decimal)inst.Item2);
            case InstuctionTyp.Replace:
                return int.Parse(aktZahl.ToString().Replace(inst.Item2.ToString(), inst.Item3.ToString()));
            case InstuctionTyp.ToOct:
                return int.Parse(Conversion.Oct(aktZahl));
            case InstuctionTyp.RemoveRightValue:
                if (aktZahl == 0) return 0;
                return (long)Math.Floor(aktZahl / 10m);
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private static List<(InstuctionTyp, int, int)> ParseInstructions(string inputLine)
    {
        /*var regexA = new Regex("^\\[([\\*\\/0-9])\\]$");
        var matches = regexA.Match(inputLine);
        for (int i = 0; i < matches.Length; i++)
        {
            var tmpstr = matches.Groups[i];
        }*/
        var retList = new List<(InstuctionTyp, int, int)>();
        var instRaw = inputLine.Replace("[", "").Replace("]", "").Split(' ');
        foreach (var inst in instRaw)
        {
            if (inst.StartsWith("*"))
            {
                retList.Add((InstuctionTyp.Multiply, int.Parse(inst.Replace("*", "")), -1));
                continue;
            }

            if (inst.StartsWith("/"))
            {
                retList.Add((InstuctionTyp.Divide, int.Parse(inst.Replace("/", "")), -1));
                continue;
            }

            if (inst.Contains("->"))
            {
                var operands = inst.Split("->");
                retList.Add((InstuctionTyp.Replace, int.Parse(operands[0]), int.Parse(operands[1])));
                continue;
            }

            if (inst == "bksp")
            {
                retList.Add((InstuctionTyp.RemoveRightValue, -1, -1));
                continue;
            }

            if (inst == "oct")
            {
                retList.Add((InstuctionTyp.ToOct, -1, -1));
                continue;
            }

            retList.Add((InstuctionTyp.Append, int.Parse(inst), -1));
        }

        return retList;
    }
}