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
using Microsoft.Win32;

namespace AdventOfCode.Year_2026.Day12;

public static class Solver
{
    const string InputFile = "Year_2026/inputs/day12_bsp.txt";
    private static string[] _inputRaw;
    private static Dictionary<char, char[,]> _raumRekursiveMap;
    private static Dictionary<char, char[,]> _raumMundaneMap;

    public static void SolveIt_1stPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long erg = 0;
        _inputRaw = File.ReadAllLines(InputFile);
        FillMapObjekte();

        Console.WriteLine(erg);
        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
    }

    private static void FillMapObjekte()
    {
        var curRoom = '\0';
        var curParseMode = 0;
        var startY = -1;
        for (int i = 0; i < _inputRaw.Length; i++)
        {
            //Room "T":
            if (_inputRaw[i].StartsWith("Room"))
            {
                curRoom = _inputRaw[i].Replace("Room \"", "").Replace("\"", "")[0];
                curParseMode = 1;
                startY = -1;
                continue;
            }

            if ((curParseMode == 1) || (curParseMode == 2))
            {
                if ((_inputRaw[i].Length == 0) && (startY == -1))
                {
                    startY = i + 1;
                }
                else if ((_inputRaw[i].Length == 0) && (startY != -1))
                {
                    var tmpMap = FillInputMapFuerBereich(startY, i);
                    Console.WriteLine("--- Room " + curRoom + " --- ");
                    WriteResultMap(tmpMap);
                    startY = i + 1;
                    if (curParseMode == 1)
                    {
                        curParseMode = 2;
                    } else if (curParseMode == 2)
                    {
                        curParseMode = -1;
                    };
                }
            }
        }
        var tmpMap2 = FillInputMapFuerBereich(startY, _inputRaw.Length);
        WriteResultMap(tmpMap2);
        var stopStr = "";
    }

    private static char[,] FillInputMapFuerBereich(int startY, int endY)
    {
        var dimY = endY - startY;
        var dimX = _inputRaw[startY].Length;
        var map = new char[dimX, dimY];
        for (var y = 0; y < dimY; y++)
        {
            for (var x = 0; x < dimX; x++)
            {
                map[x, y] = _inputRaw[y + startY][x];
            }
        }

        return map;
    }

    private static void WriteResultMap(char[,] map)
    {
        var resultCnt = 0;
        for (int y = 0; y < map.GetLength(1); y++)
        {
            var newLineStr = "";
            for (int x = 0; x < map.GetLength(0); x++)
            {
                newLineStr += map[x, y];
            }

            Console.WriteLine(newLineStr);
        }
    }


    public static void SolveIt_2ndPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long erg = 0;
        _inputRaw = File.ReadAllLines(InputFile);

        Console.WriteLine(erg);
        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
    }

    /*private static void FillInputMap()
    {
        _map = new char[_borderX, _borderY];
        for (var y = 0; y < _borderY; y++)
        {
            for (var x = 0; x < _borderX; x++)
            {
                if (_inputRaw[y].Length > x) _map[x, y] = _inputRaw[y][x];
            }
        }
    }*/
}