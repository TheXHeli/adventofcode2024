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

enum Anschluss
{
    Links,
    Rechts,
    Oben,
    Unten
}

public static class Solver
{
    const string InputFile = "Year_2026/inputs/day12_bsp.txt";
    private static string[] _inputRaw;
    private static Dictionary<char, char[,]> _raumRekursiveMap = new Dictionary<char, char[,]>();

    private static Dictionary<char, char[,]> _raumMundaneMap = new Dictionary<char, char[,]>();

    //Key = Zielausgang (Anschluss-Enum), Value = laenge des Pfades
    //davor raum und ebene als Keys
    //Dictionary<long, List<(long pos, int distanz)
    private static Dictionary<char, Dictionary<int, Dictionary<Anschluss, List<(Anschluss, long)>>>>
        _pfadlaengenJeEbeneUndRaum =
            new Dictionary<char, Dictionary<int, Dictionary<Anschluss, List<(Anschluss, long)>>>>();


    private static readonly List<Anschluss> AlleAnschluesse =
        [Anschluss.Links, Anschluss.Rechts, Anschluss.Oben, Anschluss.Unten];


    public static void SolveIt_1stPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long erg = 0;
        _inputRaw = File.ReadAllLines(InputFile);
        FillMapObjekte();
        InitEbene0();
        FuehreRekursionAus(1);

        Console.WriteLine(erg);
        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
    }

    private static void FuehreRekursionAus(int tiefe)
    {
        var dimX = _raumMundaneMap['T'].GetLength(0);
        var dimY = _raumMundaneMap['T'].GetLength(1);
        //Knoten: Beispiel 3x3 Map
        // Oben = Unten  0  1  2
        // Links Rechts 3  4  5  6
        // Unten= Oben   7  8  9  
        // Oben=Unten   10 11 12 13
        //               14 15 16
        // deltaKnotenWiederholung = 7
        foreach (var rekMapAktRaum in _raumRekursiveMap)
        {
            for (int y = 0; y < dimY; y++)
            {
                for (int x = 0; x < dimX; x++)
                {
                    var einzusetztenderRaum = rekMapAktRaum.Value[x, y];
                    var einzusetzendeKnotenMap = _pfadlaengenJeEbeneUndRaum[einzusetztenderRaum][tiefe - 1];
                    var knotenPosFuerAnschlussDict = new Dictionary<Anschluss, long>();
                    var deltaKnotenWiederholung = dimX * 2 + 1;
                    knotenPosFuerAnschlussDict.Add(Anschluss.Links, y * deltaKnotenWiederholung + dimX + x);
                    knotenPosFuerAnschlussDict.Add(Anschluss.Rechts, y * deltaKnotenWiederholung + dimX + x + 1);
                    knotenPosFuerAnschlussDict.Add(Anschluss.Oben, y * deltaKnotenWiederholung + x);
                    knotenPosFuerAnschlussDict.Add(Anschluss.Unten, (y + 1) * deltaKnotenWiederholung + x);

                    foreach (var einzelKnotenVerbindunden in einzusetzendeKnotenMap)
                    {
                        //knotenPosFuerAnschluss
                    }
                }
            }

            break;
        }
    }

    private static void InitEbene0()
    {
        var dimX = _raumMundaneMap['T'].GetLength(0);
        var dimY = _raumMundaneMap['T'].GetLength(1);
        var knotenPosAnschlussRichtung = GetKnotenPosProAnschlussRichtung(dimX, dimY);
        foreach (var map in _raumMundaneMap)
        {
            _pfadlaengenJeEbeneUndRaum.Add(map.Key,
                new Dictionary<int, Dictionary<Anschluss, List<(Anschluss, long)>>>());
            WriteResultMap(map.Value);
            var kanten = ErzeugeKanten(map.Value);
            var resultDict = new Dictionary<Anschluss, List<(Anschluss, long)>>();
            foreach (var anschluss in knotenPosAnschlussRichtung)
            {
                var vorgaenger = DijkstraErmittlung(anschluss.Value, kanten, map.Value);
                var listAnschlussEntfernungen =
                    GetEntfernungsListZuKnoten(anschluss.Key, knotenPosAnschlussRichtung, vorgaenger);
                resultDict.Add(anschluss.Key, listAnschlussEntfernungen);
            }

            _pfadlaengenJeEbeneUndRaum[map.Key].Add(0, resultDict);
        }

        var stopStr = "";
    }

    private static List<(Anschluss, long)> GetEntfernungsListZuKnoten(Anschluss startKnoten,
        Dictionary<Anschluss, long> knotenPosAnschlussRichtung,
        Dictionary<long, long> vorgaenger)
    {
        var retval = new List<(Anschluss, long)>();
        foreach (var zielKnoten in knotenPosAnschlussRichtung.Where(a => a.Key != startKnoten))
        {
            var steps = LaengeZuZielFinden(vorgaenger, zielKnoten.Value);
            if (steps != -1) retval.Add((zielKnoten.Key, steps));
        }

        return retval;
    }

    private static Dictionary<Anschluss, long> GetKnotenPosProAnschlussRichtung(int dimX, int dimY)
    {
        var resultDict = new Dictionary<Anschluss, long>();

        //Links Mitte:
        var zielKnoten = (dimY / 2) * dimX;
        resultDict.Add(Anschluss.Links, zielKnoten);
        //Oben Mitte:
        zielKnoten = dimX / 2;
        resultDict.Add(Anschluss.Oben, zielKnoten);
        //Rechts Mitte:
        zielKnoten = (dimY / 2) * dimX + dimX - 1;
        resultDict.Add(Anschluss.Rechts, zielKnoten);
        //Unten Mitte:
        zielKnoten = (dimY - 1) * dimX + dimY / 2;
        resultDict.Add(Anschluss.Unten, zielKnoten);

        return resultDict;
    }

    private static Dictionary<long, List<(long pos, int distanz)>> ErzeugeKanten(char[,] map)
    {
        var retKanten = new Dictionary<long, List<(long pos, int distanz)>>();
        var dimX = map.GetLength(0);
        var dimY = map.GetLength(1);
        for (int y = 0; y < dimX; y++)
        {
            for (int x = 0; x < dimX; x++)
            {
                var curKnoten = y * dimX + x;
                var curElem = map[x, y];

                foreach (var anschluss in AlleAnschluesse)
                {
                    var zielKnoten = GetZielKnoten(x, y, dimX, dimY, curElem, map, anschluss);
                    if (zielKnoten != -1)
                    {
                        if (!retKanten.ContainsKey(curKnoten)) retKanten.Add(curKnoten, []);
                        retKanten[curKnoten].Add((zielKnoten, 1));
                        //Console.WriteLine($"{curKnoten}_{zielKnoten}");
                    }
                }
            }
        }

        return retKanten;
    }

    private static int GetZielKnoten(int x, int y, int dimX, int dimY, char curElem, char[,] map, Anschluss anschluss)
    {
        if (curElem == '#') return -1;
        if (curElem == '\0') return -1;
        switch (anschluss)
        {
            case Anschluss.Links:
                if (x <= 0) return -1;
                if (map[x - 1, y] == '#') return -1;
                return y * dimX + x - 1;
            case Anschluss.Rechts:
                if (x >= dimX - 1) return -1;
                if (map[x + 1, y] == '#') return -1;
                return y * dimX + x + 1;
            case Anschluss.Oben:
                if (y <= 0) return -1;
                if (map[x, y - 1] == '#') return -1;
                return (y - 1) * dimX + x;
            case Anschluss.Unten:
                if (y >= dimY - 1) return -1;
                if (map[x, y + 1] == '#') return -1;
                return (y + 1) * dimX + x;
            default:
                throw new ArgumentOutOfRangeException(nameof(anschluss), anschluss, null);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="startKnoten"></param>
    /// <param name="kanten"></param>
    /// <param name="map"></param>
    /// <param name="modus">1 = Vier Türen erzeugen</param>
    private static Dictionary<long, long> DijkstraErmittlung(long startKnoten,
        Dictionary<long, List<(long pos, int distanz)>> kanten, char[,] map)
    {
        var dimX = map.GetLength(0);
        var dimY = map.GetLength(1);
        var vorgaenger = new Dictionary<long, long>();
        vorgaenger.Add(startKnoten, -1);

        var distanzZuStart = new Dictionary<long, int>();
        foreach (var kante in kanten)
        {
            distanzZuStart.Add(kante.Key, int.MaxValue);
        }

        distanzZuStart[startKnoten] = 0;

        //elemposition, distanzsumme!
        var elemDistanzListe = new PriorityQueue<long, int>();
        elemDistanzListe.Enqueue(startKnoten, 0);

        while (elemDistanzListe.TryDequeue(out var curElem, out int curDistanzSumme))
        {
            if (curDistanzSumme > distanzZuStart[curElem]) continue; // veralteter Eintrag (Zwischenergebnis zu hoch)
            if (!kanten.ContainsKey(curElem)) continue;

            foreach (var kante in kanten[curElem])
            {
                if (curDistanzSumme + kante.distanz < distanzZuStart[kante.pos])
                {
                    distanzZuStart[kante.pos] = curDistanzSumme + kante.distanz;
                    vorgaenger[kante.pos] = curElem;
                    elemDistanzListe.Enqueue(kante.pos, distanzZuStart[kante.pos]);
                }
            }
        }

        return vorgaenger;
    }

    private static long LaengeZuZielFinden(Dictionary<long, long> vorgaenger, long zielKnoten)
    {
        long steps = 0;
        var abbr = false;
        long vorgaengerKnoten = zielKnoten;
        do
        {
            if (!vorgaenger.ContainsKey(vorgaengerKnoten))
            {
                break;
            }

            vorgaengerKnoten = vorgaenger[vorgaengerKnoten];
            if (vorgaengerKnoten > 0)
            {
                steps++;
            }
        } while (vorgaengerKnoten > 0 && !abbr);

        if (vorgaengerKnoten == -1) return steps;

        return -1;
    }


    /*private static (int x, int y) GetXYFromPos(long kantePos)
    {
        var x = (int)kantePos % _borderX;
        var y = (int)kantePos / _borderX;
        return (x, y);
    }*/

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
                    startY = i + 1;
                    if (curParseMode == 1)
                    {
                        _raumRekursiveMap.Add(curRoom, tmpMap);
                        curParseMode = 2;
                    }
                    else if (curParseMode == 2)
                    {
                        _raumMundaneMap.Add(curRoom, tmpMap);
                        curParseMode = -1;
                    }

                    ;
                }
            }
        }

        var tmpMap2 = FillInputMapFuerBereich(startY, _inputRaw.Length);
        _raumMundaneMap.Add(curRoom, tmpMap2);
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