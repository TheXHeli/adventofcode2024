using System.Diagnostics;
using System.Dynamic;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace AdventOfCode.Year_2026.Day9;

enum Anschluss
{
    Links,
    Rechts,
    Oben,
    Unten
}

public static class Solver
{
    const string InputFile = "Year_2026/inputs/day9_1.txt";
    private static string[] _inputRaw;
    private static char[,] _map;
    private static int _borderX;
    private static int _borderY;

    private static Dictionary<char, List<Anschluss>> _anschlussConfig =
        new Dictionary<char, List<Anschluss>>();

    private static Dictionary<char, long> _pcbKosten = new Dictionary<char, long>();

    private static List<Anschluss> _alleAnschluesse =
        [Anschluss.Links, Anschluss.Rechts, Anschluss.Oben, Anschluss.Unten];

    public static void SolveIt_1stPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long gesCnt = 0;
        _inputRaw = File.ReadAllLines(InputFile);

        _borderY = _inputRaw.Length + 2;
        _borderX = _inputRaw[0].Length + 2;

        FillInputMap();
        FillAnschlussConfig();
        WriteResultMap();
        TryToResolve();


        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
    }

    private static void FillAnschlussConfig()
    {
        //Anschluss.Links, Anschluss.Rechts, Anschluss.Oben, Anschluss.Unten
        _anschlussConfig.Add('F', [Anschluss.Rechts, Anschluss.Unten]);
        _anschlussConfig.Add('J', [Anschluss.Oben, Anschluss.Links]);
        _anschlussConfig.Add('7', [Anschluss.Links, Anschluss.Unten]);
        _anschlussConfig.Add('L', [Anschluss.Oben, Anschluss.Rechts]);
        _anschlussConfig.Add('-', [Anschluss.Links, Anschluss.Rechts]);
        _anschlussConfig.Add('|', [Anschluss.Oben, Anschluss.Unten]);
        _anschlussConfig.Add('.', []);
        _anschlussConfig.Add('#', []);
        _pcbKosten.Add('|', 2);
        _pcbKosten.Add('-', 3);
        _pcbKosten.Add('F', 5);
        _pcbKosten.Add('7', 7);
        _pcbKosten.Add('L', 11);
        _pcbKosten.Add('J', 13);
    }

    private static void TryToResolve()
    {
        var changed = false;
        do
        {
            changed = false;
            for (int y = 1; y < _borderY - 1; y++)
            {
                for (int x = 1; x < _borderX - 1; x++)
                {
                    var elemToWrite = '\0';
                    if (PasstElement(x, y, 'F')) elemToWrite = 'F';
                    if (PasstElement(x, y, '7')) elemToWrite = '7';
                    if (PasstElement(x, y, 'J')) elemToWrite = 'J';
                    if (PasstElement(x, y, 'L')) elemToWrite = 'L';
                    if (PasstElement(x, y, '-')) elemToWrite = '-';
                    if (PasstElement(x, y, '|')) elemToWrite = '|';
                    if (elemToWrite != '\0')
                    {
                        _map[x, y] = elemToWrite;
                        changed = true;
                    }
                }
            }

            WriteResultMap();
        } while (changed);

        //Kosten ermitteln
        long kosten = 0;
        for (int y = 1; y < _borderY - 1; y++)
        {
            for (int x = 1; x < _borderX - 1; x++)
            {
                if (_pcbKosten.ContainsKey(_map[x, y]))
                {
                    var faktor = 1 + (y - 1) + (x - 1) * 1000;
                    kosten += faktor * _pcbKosten[_map[x, y]];
                }
            }
        }
        Console.WriteLine(kosten);
    }

    private static bool PasstElement(int x, int y, char elem)
    {
        if (_map[x, y] != '.') return false;
        //Anschlüsse von den Umgebenen Elementen hin zu dem neuen prüfen, nicht umgekehrt
        //das neue Element muss sich fluent integrieren können und keine Konflikte erzeugen
        var configCur = _anschlussConfig[elem];
        var configCurReste = _alleAnschluesse.Where(a => !configCur.Contains(a)).ToList();

        if (_map[x - 1, y] != '.')
        {
            var configLinks = _anschlussConfig[_map[x - 1, y]];
            if (configLinks.Contains(Anschluss.Rechts) && !configCur.Contains(Anschluss.Links)) return false;
            if (configCur.Contains(Anschluss.Links) && !configLinks.Contains(Anschluss.Rechts)) return false;
        }

        if (_map[x + 1, y] != '.')
        {
            var configRechts = _anschlussConfig[_map[x + 1, y]];
            if (configRechts.Contains(Anschluss.Links) && !configCur.Contains(Anschluss.Rechts)) return false;
            if (configCur.Contains(Anschluss.Rechts) && !configRechts.Contains(Anschluss.Links)) return false;
        }

        if (_map[x, y - 1] != '.')
        {
            var configOben = _anschlussConfig[_map[x, y - 1]];
            if (configOben.Contains(Anschluss.Unten) && !configCur.Contains(Anschluss.Oben)) return false;
            if (configCur.Contains(Anschluss.Oben) && !configOben.Contains(Anschluss.Unten)) return false;
        }

        if (_map[x, y + 1] != '.')
        {
            var configUnten = _anschlussConfig[_map[x, y + 1]];
            if (configUnten.Contains(Anschluss.Oben) && !configCur.Contains(Anschluss.Unten)) return false;
            if (configCur.Contains(Anschluss.Unten) && !configUnten.Contains(Anschluss.Oben)) return false;
        }

        //Element passt grundsätzlich, nun prüfen ob volle echte zwei Verbindungen exisieren, dann true
        //Falls nicht, müssen die nicht verbundenen Kanten an nicht . elementen angrenzen

        var allesEchteElemente = true;
        foreach (var tmpEntry in configCur)
        {
            var seitenElement = GetElementFromCurPosAndConfig(x, y, tmpEntry);
            if (seitenElement == '.') allesEchteElemente = false;
        }

        if (allesEchteElemente) return true;

        allesEchteElemente = true;
        foreach (var tmpEntry in configCurReste)
        {
            var seitenElement = GetElementFromCurPosAndConfig(x, y, tmpEntry);
            if (seitenElement == '.') allesEchteElemente = false;
        }

        return allesEchteElemente;
    }

    private static char GetElementFromCurPosAndConfig(int x, int y, Anschluss anschluss)
    {
        switch (anschluss)
        {
            case Anschluss.Links:
                return _map[x - 1, y];
            case Anschluss.Rechts:
                return _map[x + 1, y];
            case Anschluss.Oben:
                return _map[x, y - 1];
            case Anschluss.Unten:
                return _map[x, y + 1];
            default:
                throw new ArgumentOutOfRangeException(nameof(anschluss), anschluss, null);
        }
    }

    public static void SolveIt_2ndPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long gesCnt = 0;
        _inputRaw = File.ReadAllLines(InputFile);
        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
    }

    private static void FillInputMap()
    {
        _map = new char[_borderX + 2, _borderY + 2];
        for (var y = 0; y < _borderY; y++)
        {
            _map[0, y] = '#';
            _map[_borderX - 1, y] = '#';
            if ((y > 0 && y < _borderY - 1))
            {
                for (var x = 1; x < _borderX - 1; x++)
                {
                    _map[x, y] = _inputRaw[y - 1][x - 1];
                }
            }
            else
            {
                for (var x = 1; x < _borderX - 1; x++)
                {
                    _map[x, y] = '#';
                }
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