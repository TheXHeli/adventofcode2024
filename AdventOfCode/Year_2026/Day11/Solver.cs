using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Dynamic;
using System.IO.Hashing;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using Google.OrTools.Init;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Google.OrTools.Sat;
using SixLabors.ImageSharp.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;

namespace AdventOfCode.Year_2026.Day11;

enum BefehlsTyp
{
    AccPlusValue,
    ValueMinusAcc
}

enum Bedingung
{
    Kleiner,
    Grosser,
    Keine
}

public static class Solver
{
    const string InputFile = "Year_2026/inputs/day11_1.txt";
    private static string[] _inputRaw;
    private static List<(BefehlsTyp befehl, long valuecalc, Bedingung bedingung, long valuebed)> _befehle = [];

    public static void SolveIt_1stPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long gesProdukt = 0;
        _inputRaw = File.ReadAllLines(InputFile);
        ParseInput();
        var erg = BefehleAusfuehren(2026);

        Console.WriteLine(erg);
        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
    }

    private static long BefehleAusfuehren(long start)
    {
        long curAcc = start;
        checked
        {
            foreach (var befehl in _befehle)
            {
                if (befehl.bedingung != Bedingung.Keine)
                {
                    if (befehl.bedingung == Bedingung.Grosser)
                    {
                        if (curAcc <= befehl.valuebed) continue;
                    }
                    else
                    {
                        if (curAcc >= befehl.valuebed) continue;
                    }
                }

                switch (befehl.befehl)
                {
                    case BefehlsTyp.AccPlusValue:
                        curAcc += befehl.valuecalc;
                        break;
                    case BefehlsTyp.ValueMinusAcc:
                        curAcc = befehl.valuecalc - curAcc;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }


        return curAcc;
    }

    private static void ParseInput()
    {
        foreach (var line in _inputRaw)
        {
            long valueCalc = 0;
            long valueBedingung = 0;
            Bedingung bedingung = Bedingung.Keine;

            //acc = acc + -1 if acc < 2384
            var tmpStr = line.Replace("acc = ", "");
            var grobSplit = tmpStr.Split(" if acc ");
            if (grobSplit.Length == 2)
            {
                var tmpstr2 = grobSplit[1];
                if (tmpstr2.StartsWith("<")) bedingung = Bedingung.Kleiner;
                if (tmpstr2.StartsWith(">")) bedingung = Bedingung.Grosser;
                tmpstr2 = grobSplit[1].Replace("< ", "").Replace("> ", "");
                valueBedingung = long.Parse(tmpstr2);
            }

            if (grobSplit[0].StartsWith("acc"))
            {
                var tmpstr2 = grobSplit[0].Replace("acc + ", "");
                valueCalc = long.Parse(tmpstr2);
                _befehle.Add((BefehlsTyp.AccPlusValue, valueCalc, bedingung, valueBedingung));
            }
            else
            {
                var tmpstr2 = grobSplit[0].Replace(" - acc", "");
                valueCalc = long.Parse(tmpstr2);
                _befehle.Add((BefehlsTyp.ValueMinusAcc, valueCalc, bedingung, valueBedingung));
            }
        }
    }

    public static void SolveIt_2ndPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long gesProdukt = 1;
        Console.WriteLine(gesProdukt);
        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
    }
}