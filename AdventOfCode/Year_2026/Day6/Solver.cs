using System.Diagnostics;
using System.Dynamic;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace AdventOfCode.Year_2026.Day6;

public static class Solver
{
    const string InputFile = "Year_2026/inputs/day6_1.txt";
    private static string[] _inputRaw;
    private static Dictionary<int, List<int>> _conDict = new Dictionary<int, List<int>>();
    private static Dictionary<int, List<int>> _conDictBothDir = new Dictionary<int, List<int>>();
    private static Dictionary<int, List<int>> _anzahlKnotenNochVerwendbareLichter = new Dictionary<int, List<int>>();
    private static int[,] _map;
    private static int _borderX;
    private static int _borderY;


    public static void SolveIt_1stPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long gesCnt = 0;
        _inputRaw = File.ReadAllLines(InputFile);
        _conDict = BuildCondict(_inputRaw);
        CreateConDictBothDir();
        var values = _conDictBothDir.Values.Select(x => x.Count).ToArray();
        _borderX = (int)Math.Sqrt(values.Length);
        _borderY = _borderX;
        _map = new int[_borderX, _borderY];
        Array.Sort(values);
        FillAnzahlKnotenNochVerwendbareLichter();
        LoeseRaetsel();


        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
        Console.WriteLine("Erg: " + _map[_borderX / 2, _borderY / 2]);
    }

    private static void LoeseRaetsel()
    {
        _map[0, 0] = _anzahlKnotenNochVerwendbareLichter[2][1];
        _anzahlKnotenNochVerwendbareLichter[2].RemoveAt(1);
        for (int y = 0; y < _borderY; y++)
        {
            for (int x = 0; x < _borderX; x++)
            {
                if (_map[x, y] != 0) continue;
                var anzahlVerbindungen = 4;
                if (y == 0 || y == _borderY - 1 || x == 0 || x == _borderX - 1) //Auf einer der Randlinien 
                {
                    anzahlVerbindungen = 3;
                    //In einer Ecke ?
                    if ((x == 0 && y == 0) || (x == 0 && y == _borderY - 1) || (x == _borderX - 1 && y == 0) ||
                        (x == _borderX - 1 && y == _borderY - 1))
                    {
                        //hier Ecke:
                        anzahlVerbindungen = 2;
                    }
                }

                //Console.WriteLine(anzahlVerbindungen);

                //Prüfe links only, oben only, beides
                if ((x > 0) && (y == 0)) //nur links kann geprüft werden
                {
                    for (int i = 0; i < _anzahlKnotenNochVerwendbareLichter[anzahlVerbindungen].Count; i++)
                    {
                        var verwendbaresLicht = _anzahlKnotenNochVerwendbareLichter[anzahlVerbindungen][i];
                        if (_conDictBothDir[verwendbaresLicht].Contains(_map[x - 1, y]))
                        {
                            _map[x, y] = verwendbaresLicht;
                            _anzahlKnotenNochVerwendbareLichter[anzahlVerbindungen].RemoveAt(i);
                            break;
                        }
                    }
                }

                if (_map[x, y] != 0) continue;

                if ((y > 0) && (x == 0)) //nur oben kann geprüft werden
                {
                    for (int i = 0; i < _anzahlKnotenNochVerwendbareLichter[anzahlVerbindungen].Count; i++)
                    {
                        var verwendbaresLicht = _anzahlKnotenNochVerwendbareLichter[anzahlVerbindungen][i];
                        if (_conDictBothDir[verwendbaresLicht].Contains(_map[x, y - 1]))
                        {
                            _map[x, y] = verwendbaresLicht;
                            _anzahlKnotenNochVerwendbareLichter[anzahlVerbindungen].RemoveAt(i);
                            break;
                        }
                    }
                }

                if (_map[x, y] != 0) continue;
                //Oben und Links prüfen, die nur oben und nur links Fälle sind oben bereits abgehakt
                for (int i = 0; i < _anzahlKnotenNochVerwendbareLichter[anzahlVerbindungen].Count; i++)
                {
                    var verwendbaresLicht = _anzahlKnotenNochVerwendbareLichter[anzahlVerbindungen][i];
                    if (_conDictBothDir[verwendbaresLicht].Contains(_map[x - 1, y]) &&
                        _conDictBothDir[verwendbaresLicht].Contains(_map[x, y - 1]))
                    {
                        _map[x, y] = verwendbaresLicht;
                        _anzahlKnotenNochVerwendbareLichter[anzahlVerbindungen].RemoveAt(i);
                        break;
                    }
                }
            }

            var stopStr = "";
        }
    }

    private static void FillAnzahlKnotenNochVerwendbareLichter()
    {
        foreach (var tmpEntry in _conDictBothDir)
        {
            if (!_anzahlKnotenNochVerwendbareLichter.ContainsKey(tmpEntry.Value.Count))
                _anzahlKnotenNochVerwendbareLichter.Add(tmpEntry.Value.Count, new List<int>());
            _anzahlKnotenNochVerwendbareLichter[tmpEntry.Value.Count].Add(tmpEntry.Key);
        }
    }

    private static void CreateConDictBothDir()
    {
        foreach (var tmpEntry in _conDict)
        {
            if (!_conDictBothDir.ContainsKey(tmpEntry.Key))
            {
                _conDictBothDir.Add(tmpEntry.Key, tmpEntry.Value);
            }
            else
            {
                _conDictBothDir[tmpEntry.Key].AddRange(tmpEntry.Value);
            }

            foreach (var tmpEntry2 in tmpEntry.Value)
            {
                if (!_conDictBothDir.ContainsKey(tmpEntry2)) _conDictBothDir.Add(tmpEntry2, new List<int>());
                _conDictBothDir[tmpEntry2].Add(tmpEntry.Key);
            }
        }
    }

    private static Dictionary<int, List<int>> BuildCondict(string[] inputRaw)
    {
        var retVal = new Dictionary<int, List<int>>();
        var key = 0;
        foreach (var line in inputRaw)
        {
            var ersterSplit = line.Split('-');
            key = int.Parse(ersterSplit[0]);
            var zweiterSplit = ersterSplit[1].Split(',');
            retVal.Add(key, zweiterSplit.Select(x => int.Parse(x)).ToList());
        }

        return retVal;
    }

    public static void SolveIt_2ndPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long gesCnt = 0;
        _inputRaw = File.ReadAllLines(InputFile);

        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
        Console.WriteLine("Erg: " + gesCnt);
    }
}