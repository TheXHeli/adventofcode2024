using System.Security.Cryptography.X509Certificates;

namespace AdventOfCode.Year_2026.Day2;

public static class Solver
{
    const string InputFile = "Year_2026/inputs/day2_1.txt";
    private static List<byte> _instructions = new List<byte>();

    public static void SolveIt_1stPart()
    {
        var inputRaw = File.ReadAllLines(InputFile);
        var instStr = inputRaw[0];
        var steps = 0;
        for (int i = 0; i < instStr.Length; i++)
        {
            switch (instStr[i])
            {
                case 'r':
                    _instructions.Add(0);
                    break;
                case 'o':
                    _instructions.Add(1);
                    break;
                case 'y':
                    _instructions.Add(2);
                    break;
                case 'g':
                    _instructions.Add(3);
                    break;
                case 'b':
                    _instructions.Add(4);
                    break;
                case 'v':
                    _instructions.Add(5);
                    break;
            }
        }

        var curPos = 0;
        for (int i = 0; i < _instructions.Count; i++)
        {
            var nextPos = _instructions[i];
            if (nextPos == curPos) steps += 6;
            if (nextPos > curPos)
            {
                steps += (nextPos - curPos);
            }

            if (nextPos < curPos)
            {
                steps += (nextPos - curPos) + 6;
            }

            curPos = nextPos;
        }

        Console.WriteLine(string.Join(",", _instructions));
        Console.WriteLine("Erg: " + steps);
    }


    public static void SolveIt_2ndPart()
    {
        var inputRaw = File.ReadAllLines(InputFile);
        var instStr = inputRaw[0];
        var steps = 0;
        for (int i = 0; i < instStr.Length; i++)
        {
            switch (instStr[i])
            {
                case 'r':
                    _instructions.Add(0);
                    break;
                case 'o':
                    _instructions.Add(1);
                    break;
                case 'y':
                    _instructions.Add(2);
                    break;
                case 'g':
                    _instructions.Add(3);
                    break;
                case 'b':
                    _instructions.Add(4);
                    break;
                case 'v':
                    _instructions.Add(5);
                    break;
            }
        }

        var curPos = 0;
        for (int i = 0; i < _instructions.Count; i++)
        {
            var retval = GetTheBestLeftPosToJump(curPos);
            if (retval.Item1 == 0) break;
            steps += retval.Item1;
            curPos = retval.Item2;
        }

        Console.WriteLine(string.Join(",", _instructions));
        Console.WriteLine("Erg: " + steps);
    }

    private static (int, int) GetTheBestLeftPosToJump(int curPos)
    {
        var laengsteEntfernung = 0;
        var foundPos = -1;
        for (int i = 0; i < _instructions.Count; i++)
        {
            if (_instructions[i] == 222) continue;
            var potentielleEntfernung = GetEntfernung(curPos, _instructions[i]);
            if (potentielleEntfernung > laengsteEntfernung)
            {
                laengsteEntfernung = potentielleEntfernung;
                foundPos = i;
            }
        }

        var retVal = (laengsteEntfernung, _instructions[foundPos]);
        _instructions[foundPos] = 222;
        return retVal;
    }

    private static int GetEntfernung(int curPos, int nextPos)
    {
        if (nextPos == curPos) return 6;
        if (nextPos > curPos)
        {
            return (nextPos - curPos);
        }

        if (nextPos < curPos)
        {
            return (nextPos - curPos) + 6;
        }

        return 0;
    }
}