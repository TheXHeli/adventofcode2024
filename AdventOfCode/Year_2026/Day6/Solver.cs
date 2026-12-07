using System.Diagnostics;
using System.Dynamic;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace AdventOfCode.Year_2026.Day6;

enum TransFormType
{
    SpiegelungX,
    SpiegelungY,
    SpiegelungSchraegLinksOben,
    SpiegelungSchraegRechtsOben,
    Drehung90,
    Drehung180,
    Drehung270,
    Nichts
}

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


    static Solver()
    {
    }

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

    public static void SolveIt_2ndPart()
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
        FillAnzahlKnotenNochVerwendbareLichter();
        LoeseRaetsel();
        TransFormAnTest();


        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
        Console.WriteLine("Erg: " + _map[_borderX / 2, _borderY / 2]);
    }

    private static void TransFormAnTest()
    {
        var lichterOrigPos = new Dictionary<int, (int, int)>();
        var lichterZielPos = new Dictionary<int, (int, int)>();
        lichterZielPos.Add(1, (47, 30));
        lichterZielPos.Add(2, (29, 59));
        lichterZielPos.Add(3, (56, 35));

        //lichterZielPos.Add(1, (11, 20));
        //lichterZielPos.Add(2, (10, 22));
        //lichterZielPos.Add(3, (12, 20));
        for (int x = 0; x < _borderX; x++)
        {
            for (int y = 0; y < _borderY; y++)
            {
                if ((_map[x, y] == 1) || (_map[x, y] == 2) || (_map[x, y] == 3) || (_map[x, y] == 2026))
                {
                    lichterOrigPos.Add(_map[x, y], (x, y));
                }
            }
        }

        var transformListe = new List<TransFormType>();
        //transformListe.Add(TransFormType.Nichts);
        //transformListe.Add(TransFormType.SpiegelungX);
        //transformListe.Add(TransFormType.SpiegelungY);
        //transformListe.Add(TransFormType.SpiegelungSchraegRechtsOben);
        //transformListe.Add(TransFormType.SpiegelungSchraegLinksOben);
        //transformListe.Add(TransFormType.Drehung90);
        transformListe.Add(TransFormType.Drehung180);
        //transformListe.Add(TransFormType.Drehung270);

        foreach (var transFormType in transformListe)
        {
            var transFormedPos = ApplyTransform(lichterOrigPos, transFormType);
            var dxDy = GetDxDy(transFormedPos, lichterZielPos);
            if (dxDy != null) CalcResultPos(((int x, int y))dxDy, transFormedPos[2026]);
        }


        var stopstr = "";
        //nicht Result: 78,75
    }

    private static Dictionary<int, (int, int)> ApplyTransform(Dictionary<int, (int x, int y)> lichterOrigPos,
        TransFormType transFormType)
    {
        var retval = new Dictionary<int, (int, int)>();
        foreach (var item in lichterOrigPos)
        {
            switch (transFormType)
            {
                case TransFormType.Nichts:
                    retval.Add(item.Key, (item.Value.x, item.Value.y));
                    break;
                case TransFormType.SpiegelungX:
                    retval.Add(item.Key, (item.Value.x, -1 * item.Value.y));
                    break;
                case TransFormType.SpiegelungY:
                    retval.Add(item.Key, (-1 * item.Value.x, item.Value.y));
                    break;
                case TransFormType.Drehung90:
                    retval.Add(item.Key, (item.Value.y, -1 * item.Value.x));
                    break;
                case TransFormType.Drehung180:
                    retval.Add(item.Key, (-1 * item.Value.x, -1 * item.Value.y));
                    break;
                case TransFormType.Drehung270:
                    retval.Add(item.Key, (-1 * item.Value.y, item.Value.x));
                    break;
                case TransFormType.SpiegelungSchraegLinksOben: //f(x) = -y
                    retval.Add(item.Key, (-1 * item.Value.y, -1 * item.Value.x));
                    break;
                case TransFormType.SpiegelungSchraegRechtsOben: //f(x)=y
                    retval.Add(item.Key, (item.Value.y, item.Value.x));
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(transFormType), transFormType, null);
            }
        }

        return retval;
    }

    private static void CalcResultPos((int x, int y) dxDy, (int x, int y) lichterOrigPos)
    {
        Console.WriteLine($"Result: {lichterOrigPos.x + dxDy.x},{lichterOrigPos.y + dxDy.y}");
    }

    private static (int, int)? GetDxDy(Dictionary<int, (int x, int y)> lichterTransformed,
        Dictionary<int, (int x, int y)> lichterZielPos)
    {
        var resultDx = -1;
        var resultDy = -1;
        var abwGefunden = false;
        foreach (var tmpEntry in lichterZielPos)
        {
            var transformedPoint = lichterTransformed[tmpEntry.Key];
            var dx = tmpEntry.Value.x - transformedPoint.x;
            var dy = tmpEntry.Value.y - transformedPoint.y;
            if (resultDx == -1) resultDx = dx;
            if (resultDy == -1) resultDy = dy;
            if (resultDx != dx || resultDy != dy) abwGefunden = true;
        }

        if (abwGefunden) return null;
        return (resultDx, resultDy);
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
}