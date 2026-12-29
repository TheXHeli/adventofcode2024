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

namespace AdventOfCode.Year_2026.Day10;

enum Anschluss
{
    Links,
    Rechts,
    Oben,
    Unten
}

public static class Solver
{
    const string InputFile = "Year_2026/inputs/day10_1.txt";
    private static string[] _inputRaw;
    private static char[,] _map;
    private static int _borderX;
    private static int _borderY;

    private static List<long> _knoten = [];
    private static List<long> _roboter = [];
    private static List<long> _shelter = [];
    private static List<int> _deltaX = [];
    private static List<int> _dimX = [];

    private static readonly List<Anschluss> AlleAnschluesse =
        [Anschluss.Links, Anschluss.Rechts, Anschluss.Oben, Anschluss.Unten];

    //key = Startknoten, List -> Liste aller Zielknoten mit entsprechendem gewicht (hier erstmal immer 1)
    private static Dictionary<long, List<(long pos, int distanz)>> _kanten = new Dictionary<long, List<(long, int)>>();

    public static void SolveIt_1stPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long gesProdukt = 1;
        _inputRaw = File.ReadAllLines(InputFile);
        _borderY = _inputRaw.Length;
        _borderX = _inputRaw.Select(row => row.Length).ToList().Max();

        //_borderX = 13;
        //_borderY = 7;

        FillInputMap();
        ErzeugeKanten();
        WriteResultMap();
        var yBereichRoboterZuordnung = new Dictionary<int, List<long>>();
        foreach (var roboter in _roboter)
        {
            var roboterPos = GetXYFromPos(roboter);
            if (!yBereichRoboterZuordnung.ContainsKey(roboterPos.y)) yBereichRoboterZuordnung.Add(roboterPos.y, []);
            yBereichRoboterZuordnung[roboterPos.y].Add(roboter);
        }


        foreach (var bereich in yBereichRoboterZuordnung)
        {
            var summeSteps = 0;
            foreach (var roboter in bereich.Value)
            {
                summeSteps += DijkstraErmittlung(roboter);
            }

            Console.WriteLine(summeSteps);
            gesProdukt *= summeSteps;
        }

        WriteResultMap();

        Console.WriteLine(gesProdukt);
        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
    }

    public static void SolveIt_2ndPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long gesCnt = 1;
        _inputRaw = File.ReadAllLines(InputFile);
        var bereiche = GetBereiche();
        foreach (var bereich in bereiche)
        {
            FillInputMapFuerBereich(bereich);
            FillRoboterUndShelterPositionen();
            WriteResultMap();
            var roboterKnoten = GetKnotenFromList(_roboter);
            var shelterKnoten = GetKnotenFromList(_shelter);
            var steps = DijkstraErmittlungSonderversion(roboterKnoten, shelterKnoten);
            gesCnt *= steps;
        }

        stopW.Stop();
        Console.WriteLine("Ergebnis: " + gesCnt);
        Console.WriteLine(stopW.Elapsed);
    }

    private static string GetKnotenFromList(List<long> knoten)
    {
        return string.Join("_", knoten);
    }

    private static void FillInputMapFuerBereich((int starty, int endeY) bereich)
    {
        _borderY = bereich.endeY - bereich.starty;
        _borderX = _inputRaw[bereich.starty].Length;

        _map = new char[_borderX, _borderY];
        for (var y = 0; y < _borderY; y++)
        {
            for (var x = 0; x < _borderX; x++)
            {
                _map[x, y] = _inputRaw[y + bereich.starty][x];
            }
        }
    }

    private static List<(int starty, int endeY)> GetBereiche()
    {
        var retVal = new List<(int starty, int endeY)>();
        var startY = -1;
        for (int i = 0; i < _inputRaw.Length; i++)
        {
            if ((_inputRaw[i].Length > 0) && (_inputRaw[i][0] == '#'))
            {
                if (startY == -1) startY = i;
            }
            else if (_inputRaw[i].Length == 0)
            {
                if (startY != -1)
                {
                    retVal.Add((startY, i));
                    startY = -1;
                }
            }
        }

        retVal.Add((startY, _inputRaw.Length));
        return retVal;
    }


    private static int DijkstraErmittlung(long startKnoten)
    {
        var vorgaenger = new Dictionary<long, long>();
        vorgaenger.Add(startKnoten, -1);

        var distanzZuStart = new Dictionary<long, int>();
        _knoten = _kanten.Select(a => a.Key).ToList();
        foreach (var kante in _kanten)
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
            foreach (var kante in _kanten[curElem])
            {
                if (curDistanzSumme + kante.distanz < distanzZuStart[kante.pos])
                {
                    //var vonKnoten = GetXYFromPos(curElem);
                    //var zuKnoten = GetXYFromPos(kante.pos);
                    //Console.WriteLine($"Von: {vonKnoten.x},{vonKnoten.y} -> {zuKnoten.x},{zuKnoten.y} ");
                    distanzZuStart[kante.pos] = curDistanzSumme + kante.distanz;
                    vorgaenger[kante.pos] = curElem;
                    elemDistanzListe.Enqueue(kante.pos, distanzZuStart[kante.pos]);
                }
            }
        }

        var steps = PassendenShelterFinden(vorgaenger);
        Console.WriteLine($"Steps: {steps}");

        return steps;
    }

    /// <summary>
    /// Idee: Nicht die Punkte des Labyrinths sind Kanten und die möglichen Wege Kanten (gesamte Karte wurde bisher vorermittelt,
    /// Sondern: Jede Konstellation ALLER Roboter einer Karte bilden einen Knoten, ebenso die Shelter zusammen, daher ist die ID jetzt string (Positionen mit _ separiert)
    /// Da nicht jede denkbarer Kombination vorab gebildet werden wird, statt bisher die verbundenen Knoten aus der Kantenliste zu nehmen, die neuen Knoten ermittelt,
    /// indem bei jedem Knoten in die vier Richtungen ein neuer Knoten (also die Kombinationen der neuen Positionen) ermittelt wird und entsprechend dann in die Queue gelegt wird
    /// falls zu diesem "neuen" Knoten (kann auch ein vorhandener sein) die Distanz geprüft wird, Distanz ist immer 1, Distanz wird hier nicht mehr an den Kanten mitgeführt sondern immer
    /// mit 1 festgelegt
    /// </summary>
    /// <param name="startKnoten"></param>
    /// <returns></returns>
    private static int DijkstraErmittlungSonderversion(string startKnoten, string shelterKnoten)
    {
        var vorgaenger = new Dictionary<string, string>();
        vorgaenger.Add(startKnoten, "");

        var distanzZuStart = new Dictionary<string, int>();
        /*_knoten = _kanten.Select(a => a.Key).ToList();
        foreach (var kante in _kanten)
        {
            distanzZuStart.Add(kante.Key, int.MaxValue);
        }*/
        distanzZuStart[startKnoten] = 0;
        var maxDistanz = 0;


        //elemposition, distanzsumme!
        var elemDistanzListe = new PriorityQueue<string, int>();
        elemDistanzListe.Enqueue(startKnoten, 0);

        var abbr = false;
        while (elemDistanzListe.TryDequeue(out var curElem, out int curDistanzSumme) && !abbr)
        {
            if (curDistanzSumme > distanzZuStart[curElem]) continue; // veralteter Eintrag (Zwischenergebnis zu hoch)
            var knotenListe = CalculateKnotenListeFromCurPosition(curElem);
            foreach (var knoten in knotenListe)
            {
                //ersetzt die eigentlich in vordefinierten Netzen initial als unendlich vorbelegten Distanzen
                if (!distanzZuStart.ContainsKey(knoten)) distanzZuStart[knoten] = int.MaxValue;
                if (curDistanzSumme + 1 < distanzZuStart[knoten])
                {
                    //var vonKnoten = GetXYFromPos(curElem);
                    //var zuKnoten = GetXYFromPos(kante.pos);
                    //Console.WriteLine($"Von: {vonKnoten.x},{vonKnoten.y} -> {zuKnoten.x},{zuKnoten.y} ");
                    if (maxDistanz < curDistanzSumme && curDistanzSumme < 100000)
                    {
                        maxDistanz = curDistanzSumme;
                        Console.WriteLine(maxDistanz);
                    }

                    distanzZuStart[knoten] = curDistanzSumme + 1;
                    vorgaenger[knoten] = curElem;
                    elemDistanzListe.Enqueue(knoten, distanzZuStart[knoten]);
                    if (knoten == shelterKnoten)
                    {
                        abbr = true;
                    }
                }
            }
        }

        Console.WriteLine("Besuchte Knoten: " + distanzZuStart.Count);
        Console.WriteLine("Noch offene Elemente in Queue: " + elemDistanzListe.Count);
        //Vorgaenger rückverfolgen, Knotenanzahl = Lösung
        int steps = 0;
        var vorgaengerKnoten = shelterKnoten;
        do
        {
            vorgaengerKnoten = vorgaenger[vorgaengerKnoten];
            if (vorgaengerKnoten != "")
            {
                //Plot muss dann für jeden der Knoten gemacht werden
                //var knotenToPlot = GetXYFromPos(vorgaengerKnoten);
                //_map[knotenToPlot.x, knotenToPlot.y] = 'o';
                steps++;
            }
        } while (vorgaengerKnoten != "");

        Console.WriteLine($"Steps: {steps}");

        return steps;
    }

    private static List<string> CalculateKnotenListeFromCurPosition(string knoten)
    {
        var retval = new List<string>();
        var listeEinzelPositionen = GetEinzelpostionenFromKnotenSplittedVersion(knoten);

        foreach (var anschluss in AlleAnschluesse)
        {
            switch (anschluss)
            {
                case Anschluss.Links:
                    var neuePositionen = new List<long>();
                    for (int i = 0; i < listeEinzelPositionen.Count; i++)
                    {
                        var einzelPos = listeEinzelPositionen[i];
                        var suchPosition = listeEinzelPositionen[i];
                        suchPosition.x += _deltaX[i];
                        suchPosition.y += 1;
                        if (_map[suchPosition.x - 1, suchPosition.y] != '#')
                        {
                            neuePositionen.Add(einzelPos.y * _dimX[i] + einzelPos.x - 1);
                        }
                        else
                        {
                            neuePositionen.Add(einzelPos.y * _dimX[i] + einzelPos.x);
                        }
                    }

                    //nur vom Urpsrungsknoten abweichende Knoten aufnehmen: 
                    var knotenToAdd = GetKnotenFromList(neuePositionen);
                    if (knotenToAdd != knoten) retval.Add(knotenToAdd);
                    break;
                case Anschluss.Rechts:
                    neuePositionen = new List<long>();
                    for (int i = 0; i < listeEinzelPositionen.Count; i++)
                    {
                        var einzelPos = listeEinzelPositionen[i];
                        var suchPosition = listeEinzelPositionen[i];
                        suchPosition.x += _deltaX[i];
                        suchPosition.y += 1;
                        if (_map[suchPosition.x + 1, suchPosition.y] != '#')
                        {
                            neuePositionen.Add(einzelPos.y * _dimX[i] + einzelPos.x + 1);
                        }
                        else
                        {
                            neuePositionen.Add(einzelPos.y * _dimX[i] + einzelPos.x);
                        }
                    }

                    //nur vom Urpsrungsknoten abweichende Knoten aufnehmen: 
                    knotenToAdd = GetKnotenFromList(neuePositionen);
                    if (knotenToAdd != knoten) retval.Add(knotenToAdd);
                    break;
                case Anschluss.Oben:
                    neuePositionen = new List<long>();
                    for (int i = 0; i < listeEinzelPositionen.Count; i++)
                    {
                        var einzelPos = listeEinzelPositionen[i];
                        var suchPosition = listeEinzelPositionen[i];
                        suchPosition.x += _deltaX[i];
                        suchPosition.y += 1;
                        if (_map[suchPosition.x, suchPosition.y - 1] != '#')
                        {
                            neuePositionen.Add((einzelPos.y - 1) * _dimX[i] + einzelPos.x);
                        }
                        else
                        {
                            neuePositionen.Add(einzelPos.y * _dimX[i] + einzelPos.x);
                        }
                    }

                    //nur vom Urpsrungsknoten abweichende Knoten aufnehmen: 
                    knotenToAdd = GetKnotenFromList(neuePositionen);
                    if (knotenToAdd != knoten) retval.Add(knotenToAdd);
                    break;
                case Anschluss.Unten:
                    neuePositionen = new List<long>();
                    for (int i = 0; i < listeEinzelPositionen.Count; i++)
                    {
                        var einzelPos = listeEinzelPositionen[i];
                        var suchPosition = listeEinzelPositionen[i];
                        suchPosition.x += _deltaX[i];
                        suchPosition.y += 1;
                        if (_map[suchPosition.x, suchPosition.y + 1] != '#')
                        {
                            neuePositionen.Add((einzelPos.y + 1) * _dimX[i] + einzelPos.x);
                        }
                        else
                        {
                            neuePositionen.Add(einzelPos.y * _dimX[i] + einzelPos.x);
                        }
                    }

                    //nur vom Urpsrungsknoten abweichende Knoten aufnehmen: 
                    knotenToAdd = GetKnotenFromList(neuePositionen);
                    if (knotenToAdd != knoten) retval.Add(knotenToAdd);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        return retval;
    }

    private static List<(int x, int y)> GetEinzelpostionenFromKnoten(string knoten)
    {
        var retval = new List<(int x, int y)>();
        var tmpList = knoten.Split("_").Select(long.Parse).ToList();
        foreach (var kodiertePostion in tmpList)
        {
            retval.Add(GetXYFromPos(kodiertePostion));
        }

        return retval;
    }

    private static List<(int x, int y)> GetEinzelpostionenFromKnotenSplittedVersion(string knoten)
    {
        var retval = new List<(int x, int y)>();
        var tmpList = knoten.Split("_").Select(long.Parse).ToList();
        for (int i = 0; i < tmpList.Count; i++)
        {
            retval.Add(GetXYFromPosSplittedVersion(tmpList[i], i));
        }

        return retval;
    }

    private static int PassendenShelterFinden(Dictionary<long, long> vorgaenger)
    {
        foreach (var shelter in _shelter)
        {
            int steps = 0;
            var abbr = false;
            long vorgaengerKnoten = shelter;
            do
            {
                if (!vorgaenger.ContainsKey(vorgaengerKnoten))
                {
                    break;
                }

                vorgaengerKnoten = vorgaenger[vorgaengerKnoten];
                if (vorgaengerKnoten > 0)
                {
                    var knotenToPlot = GetXYFromPos(vorgaengerKnoten);
                    _map[knotenToPlot.x, knotenToPlot.y] = 'o';
                    steps++;
                }
            } while (vorgaengerKnoten > 0 && !abbr);

            if (vorgaengerKnoten == -1) return steps;
        }

        return -1;
    }

    private static (int x, int y) GetXYFromPos(long kantePos)
    {
        var x = (int)kantePos % _borderX;
        var y = (int)kantePos / _borderX;
        return (x, y);
    }

    private static (int x, int y) GetXYFromPosSplittedVersion(long kantePos, int idx)
    {
        var x = (int)kantePos % _dimX[idx];
        var y = (int)kantePos / _dimX[idx];
        return (x, y);
    }

    private static void ErzeugeKanten()
    {
        for (int y = 0; y < _borderY; y++)
        {
            for (int x = 0; x < _borderX; x++)
            {
                var curKnoten = y * _borderX + x;
                var curElem = _map[x, y];
                if (curElem == '@') _roboter.Add(curKnoten);
                if (curElem == 'S') _shelter.Add(curKnoten);

                foreach (var anschluss in AlleAnschluesse)
                {
                    var zielKnoten = GetZielKnoten(x, y, curElem, anschluss);
                    if (zielKnoten != -1)
                    {
                        if (!_kanten.ContainsKey(curKnoten)) _kanten.Add(curKnoten, []);
                        _kanten[curKnoten].Add((zielKnoten, 1));
                        Console.WriteLine($"{curKnoten}_{zielKnoten}");
                    }
                }
            }
        }
    }

    private static void FillRoboterUndShelterPositionen()
    {
        List<(int x, int y)> roboterTemp = [];
        List<(int x, int y)> shelterTemp = [];
        _roboter = [];
        _shelter = [];
        _deltaX = [];
        _dimX = [];
        for (int y = 0; y < _borderY; y++)
        {
            for (int x = 0; x < _borderX; x++)
            {
                var curKnoten = y * _borderX + x;
                var curElem = _map[x, y];
                if (curElem == '@') roboterTemp.Add((x, y));
                if (curElem == 'S') shelterTemp.Add((x, y));
            }
        }

        for (int i = 0; i < roboterTemp.Count; i++)
        {
            _deltaX.Add(roboterTemp[i].x);
            _roboter.Add(0);
        }

        for (int i = 1; i < _deltaX.Count; i++)
        {
            _dimX.Add(_deltaX[i] - _deltaX[i - 1] - 1);
        }

        _dimX.Add(_borderX - _deltaX[^1] - 1);

        for (int i = 0; i < _dimX.Count; i++)
        {
            _shelter.Add((shelterTemp[i].y - 1) * _dimX[i] + shelterTemp[i].x - _deltaX[i]);
        }
    }

    private static int GetZielKnoten(int x, int y, char curElem, Anschluss anschluss)
    {
        if (curElem == '#') return -1;
        if (curElem == '\0') return -1;
        switch (anschluss)
        {
            case Anschluss.Links:
                if (_map[x - 1, y] == '#') return -1;
                return y * _borderX + x - 1;
                break;
            case Anschluss.Rechts:
                if (_map[x + 1, y] == '#') return -1;
                return y * _borderX + x + 1;
                break;
            case Anschluss.Oben:
                if (_map[x, y - 1] == '#') return -1;
                return (y - 1) * _borderX + x;
                break;
            case Anschluss.Unten:
                if (_map[x, y + 1] == '#') return -1;
                return (y + 1) * _borderX + x;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(anschluss), anschluss, null);
        }

        return -1;
    }


    private static void FillInputMap()
    {
        _map = new char[_borderX, _borderY];
        for (var y = 0; y < _borderY; y++)
        {
            for (var x = 0; x < _borderX; x++)
            {
                if (_inputRaw[y].Length > x) _map[x, y] = _inputRaw[y][x];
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