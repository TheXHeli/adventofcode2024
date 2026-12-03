using System.Diagnostics;
using System.Dynamic;
using System.Security.Cryptography.X509Certificates;

namespace AdventOfCode.Year_2026.Day3;

public static class Solver
{
    const string InputFile = "Year_2026/inputs/day3_1.txt";
    private static string[] _inputRaw;
    private static char[,] _map;
    private static int _borderX;
    private static int _borderY;


    public static void SolveIt_1stPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        var gesCnt = 0;
        _inputRaw = File.ReadAllLines(InputFile);
        _borderY = _inputRaw.Length;
        _borderX = _inputRaw[0].Length;

        FillInputMap();
        for (int y = 0; y < _borderY - 1; y++)
        {
            for (int x = 0; x < _borderX - 1; x++)
            {
                gesCnt += GetAllQuadrateNachRechtsUnten(x, y);
            }
        }

        WriteResultMap();


        WriteResultMap();
        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
        Console.WriteLine("Erg: " + gesCnt);
    }

    public static void SolveIt_2ndPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        var gesCnt = 0;
        _inputRaw = File.ReadAllLines(InputFile);
        _borderY = _inputRaw.Length;
        _borderX = _inputRaw[0].Length;

        FillInputMap();
        WriteResultMap();

        for (int y = 0; y < _borderY - 1; y++)
        {
            for (int x = 0; x < _borderX - 1; x++)
            {
                gesCnt += GetAllQuadrateNachRechtsUntenMitRotation(x, y);
            }
        }

        WriteResultMap();
        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
        Console.WriteLine("Erg: " + gesCnt);
    }

    //alle Kombinationen aus X und Y als dx,dy probieren, bis zur maximalen Ausdehnung daher nun auch Math.Max
    private static int GetAllQuadrateNachRechtsUntenMitRotation(int startX, int startY)
    {
        if (startX == 4 && startY == 0)
        {
            var tmpstr = _map[startX, startY];
        }

        var maxDiagSteps = Math.Max(_borderX - startX - 1, _borderY - startY - 1);
        var anzahlQuadrate = 0;
        for (int x = 1; x <= maxDiagSteps; x++)
        {
            for (int y = 0; y <= maxDiagSteps; y++)
            {
                //if (x == 0 && y == 0) continue; //ein einstiges 0 ist erlaubt, das denkt den Part 1 Fall ab
                if (x == 2 && y == 4)
                {
                    var stopStr1 = "";
                }

                if (CheckIfQuadratAnDieserPositionMitDxDy(startX, startY, x, y))
                {
                    Console.WriteLine($"sx: {startX}, sy: {startY}, dx: {x}, dy: {y} ");
                    anzahlQuadrate++;
                }
            }
        }

        return anzahlQuadrate;
    }

    private static bool CheckIfQuadratAnDieserPositionMitDxDy(int startX, int startY, int dx, int dy)
    {
        var curX = startX;
        var curY = startY;
        if (CheckIfTreeIsInTheMapAndOnThisPosition(startX, startY))
        {
            curX += dx;
            curY += dy;
            if (CheckIfTreeIsInTheMapAndOnThisPosition(curX, curY))
            {
                curX -= dy;
                curY += dx;
                if (CheckIfTreeIsInTheMapAndOnThisPosition(curX, curY))
                {
                    curX -= dx;
                    curY -= dy;
                    if (CheckIfTreeIsInTheMapAndOnThisPosition(curX, curY)) return true;
                }
            }
        }

        return false;
    }

    private static bool CheckIfTreeIsInTheMapAndOnThisPosition(int x, int y)
    {
        if ((x < _borderX && y < _borderY) && (x >= 0) && (y >= 0) && (_map[x, y] == '#')) return true;
        return false;
    }

    private static int GetAllQuadrateNachRechtsUnten(int startX, int startY)
    {
        var maxDiagSteps = Math.Min(_borderX - startX - 1, _borderY - startY - 1);
        var anzahlQuadrate = 0;
        for (int i = 1; i <= maxDiagSteps; i++)
        {
            if (CheckIfQuadratAnDieserPosition(startX, startY, i))
            {
                anzahlQuadrate++;
            }
        }

        return anzahlQuadrate;
    }

    private static bool CheckIfQuadratAnDieserPosition(int startX, int startY, int groesse)
    {
        if ((_map[startX, startY] == '#') && (_map[startX + groesse, startY] == '#') &&
            (_map[startX, startY + groesse] == '#') && (_map[startX + groesse, startY + groesse] == '#')) return true;
        return false;
    }


    private static void FillInputMap()
    {
        _map = new char[_inputRaw[0].Length, _inputRaw.Length];
        for (var y = 0; y < _borderY; y++)
        {
            for (var x = 0; x < _borderX; x++)
            {
                _map[x, y] = _inputRaw[y][x];
            }
        }
    }

    private static void WriteResultMap()
    {
        var resultCnt = 0;
        for (int y = 0; y < _map.GetLength(1); y++)
        {
            var newLineStr = "";
            for (int x = 0; x < _map.GetLength(0); x++)
            {
                newLineStr += _map[x, y];
            }

            Console.WriteLine(newLineStr);
        }
    }
}