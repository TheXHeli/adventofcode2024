using System.Diagnostics;
using System.Dynamic;
using System.Security.Cryptography.X509Certificates;

namespace AdventOfCode.Year_2026.Day4;

public static class Solver
{
    const string InputFile = "Year_2026/inputs/day4_1.txt";
    private static string[] _inputRaw;

    public static void SolveIt_1stPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        var gesCnt = 0;
        _inputRaw = File.ReadAllLines(InputFile);

        foreach (var line in _inputRaw)
        {
            gesCnt += CalculateMinInsLaenge(line);
        }

        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
        Console.WriteLine("Erg: " + gesCnt);
    }

    private static int CalculateMinInsLaenge(string line)
    {
        for (int blockLaenge = 1; blockLaenge <= line.Length; blockLaenge++)
        {
            var minInstLaenge = CalcInsLaenge(line, blockLaenge);
            if (minInstLaenge > 0) return minInstLaenge;
        }

        return line.Length;
    }

    private static int CalcInsLaenge(string line, int blockLaenge)
    {
        if (line == "o??v???y")
        {
            var tmpstr = "";
        }

        // braucht 4 Instruction
        // ? ? b g ? v ? ? - blockLaenge = 1
        // ? 
        // ? 
        // b
        // g
        // ....
        
        // ? ? b g ? v ? ? - blockLaenge = 2
        // ? ?
        // b g 
        // ? v
        // ? ?
        // ....

        // ? ? b g ? v ? ? - blockLaenge = 3
        // ? ? b
        // g ? v 
        // ? ?
        //
        // ? ? b g ? v ? ? - blockLaenge = 4
        // ? ? b g
        // ? v ? ? 
        var ySteps = (line.Length / blockLaenge);
        if ((line.Length % blockLaenge) != 0) ySteps++;
        var lastRealChar = '?';
        var curChar = '?';
        //Console.WriteLine($"Input: {line}");
        /*Console.WriteLine($"blockLaenge: {blockLaenge}, ySteps: {ySteps} ");

        for (int i = 0; i < blockLaenge; i++)
        {
            var colStr = "";
            for (int y = 0; y < ySteps; y++)
            {
                var xPos = y * blockLaenge + i;
                if (xPos < line.Length)
                {
                    curChar = line[xPos];
                }
                else
                {
                    curChar = '?';
                }

                colStr += curChar;
            }

            Console.WriteLine(colStr);
        }*/
        //Calc
        for (int i = 0; i < blockLaenge; i++)
        {
            lastRealChar = '?';
            var colStr = "";
            for (int y = 0; y < ySteps; y++)
            {
                var xPos = y * blockLaenge + i;
                if (xPos < line.Length)
                {
                    curChar = line[xPos];
                }
                else
                {
                    curChar = '?';
                }
                if (curChar == '?') continue;
                if (lastRealChar == '?')
                {
                    lastRealChar = curChar;
                    continue;
                }
                if (curChar != lastRealChar)
                {
                    return -1;
                }
            }
        }

        return blockLaenge;
    }

    public static void SolveIt_2ndPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        var gesCnt = 0;
        _inputRaw = File.ReadAllLines(InputFile);

        var kombiline = "";
        foreach (var line in _inputRaw)
        {
            kombiline += line;
        }
        gesCnt += CalculateMinInsLaenge(kombiline);
        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
        Console.WriteLine("Erg: " + gesCnt);
    }
}