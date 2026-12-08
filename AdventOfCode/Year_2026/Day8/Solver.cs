using System.Diagnostics;
using System.Dynamic;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace AdventOfCode.Year_2026.Day8;

public static class Solver
{
    const string InputFile = "Year_2026/inputs/day8_1.txt";
    private static string[] _inputRaw;

    public static void SolveIt_1stPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long gesCnt = 0;
        _inputRaw = File.ReadAllLines(InputFile);
        var seed = _inputRaw[0].Replace("Seed: ", "");
        var pwStartPos = int.Parse(_inputRaw[1].Replace("Password start: ", ""));
        var pwLength = int.Parse(_inputRaw[2].Replace("Password length: ", ""));
        var resultStr = seed;
        var startPointer = 0;
        var curLaenge = 1;
        do
        {
            resultStr += ReverseString(resultStr.Substring(startPointer, curLaenge));
            startPointer += 1;
            curLaenge++;
        } while (resultStr.Length < pwStartPos + pwLength);

        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
        Console.WriteLine("Erg: " + resultStr.Substring(pwStartPos - 1, pwLength));
    }

    private static string ReverseString(string substring)
    {
        return string.Join("", substring.Reverse());
    }

    public static void SolveIt_2ndPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long gesCnt = 0;
        _inputRaw = File.ReadAllLines(InputFile);
        var seed = _inputRaw[0].Replace("Seed: ", "");
        var pwStartPos = long.Parse(_inputRaw[1].Replace("Password start: ", ""));
        var pwLength = int.Parse(_inputRaw[2].Replace("Password length: ", ""));
        pwStartPos += 100000000000000;
        //SUmme von 1-n -> (n+1)*(n/2) 
        //  n = (sqrt(1 + 8x)-1)
        for (int i = 0; i < 11; i++)
        {
            long untereGrenzeOrig = i;
            long obereGrenzeOrig = i * 2;
            long untereGrenze = GetPosFromStep(i) + seed.Length;
            long obereGrenze = GetPosFromStep(i) + i + seed.Length;

            Console.WriteLine(
                $"Step: {i}  Unten: {untereGrenzeOrig}-{obereGrenzeOrig} Oben: {untereGrenze}-{obereGrenze}");
        }

        var resultStr = "";
        for (long i = 0; i < pwLength; i++)
        {
            long newIdx = pwStartPos - 1 + i;
            do
            {
                newIdx = GetNewIdx(newIdx, seed.Length);
            } while (newIdx >= seed.Length);

            resultStr += seed.Substring((int)newIdx, 1);
        }
        
        /*for (int i = 59; i < 70; i++)
        {
            decimal n = GetStepFromPos(i, seed.Length);
        }*/

        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
        Console.WriteLine("Erg: " + resultStr);
        //cqvvnbhdncqhrvnb
    }

    private static long GetStepFromPos(long idx, int seedLaenge)
    {
        var n = Math.Floor((Math.Sqrt(1 + 8 * (idx - seedLaenge)) - 1) / 2);
        //Console.WriteLine($"Step: {n}  Idx: {idx}");
        return (long)n;
    }

    private static long GetNewIdx(long curIdx, int seedLaenge)
    {
        var stepNr = GetStepFromPos(curIdx, seedLaenge);
        long untereGrenzeOrig = stepNr;
        long obereGrenzeOrig = stepNr * 2;
        long untereGrenze = GetPosFromStep(stepNr) + seedLaenge;
        long obereGrenze = GetPosFromStep(stepNr) + stepNr + seedLaenge;
        Console.WriteLine(
            $"Step: {stepNr}  Unten: {untereGrenzeOrig}-{obereGrenzeOrig} Oben: {untereGrenze}-{obereGrenze}");
        return obereGrenze - curIdx + untereGrenzeOrig;
    }

    private static long GetPosFromStep(long findStep)
    {
        //SUmme von 1-n -> (n+1)*(n/2)
        return (long)((findStep + 1) * ((decimal)findStep / 2));
    }
}