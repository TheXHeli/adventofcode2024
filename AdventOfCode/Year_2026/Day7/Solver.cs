using System.Diagnostics;
using System.Dynamic;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using AdventOfCode.Common;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace AdventOfCode.Year_2026.Day7;

enum InsType
{
    Point,
    Delta,
    Beetween,
    BeetweenUmgestellt
}

public static class Solver
{
    const string InputFile = "Year_2026/inputs/day7_1.txt";
    private static string[] _inputRaw;
    private static int[,] _map;
    private static int _borderX;
    private static int _borderY;

    private static Dictionary<string, List<(InsType insType, int x, int y, string depOn1, string depOn2)>>
        _instuctions =
            new Dictionary<string, List<(InsType insType, int x, int y, string depOn1, string depOn2)>>();

    private static Dictionary<string, int> _keySpalenZuordnung = new Dictionary<string, int>();

    public static void SolveIt_1stPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long gesCnt = 0;
        _inputRaw = File.ReadAllLines(InputFile);
        ParseInstructions();

        //hier könnte es einen Fallstrick geben mit sich gegenseitig
        //ändernen Instruktionen, sodass es so aussieht als wenn immer was passiert
        var hasChanged = false;
        var cnt = 0;
        do
        {
            hasChanged = false;
            var alleKeys = _instuctions.Keys.ToList();

            for (int i = 0; i < _instuctions.Keys.Count; i++)
            {
                var aktKey = alleKeys[i];
                var curObj = _instuctions[aktKey];
                hasChanged |= OperationAusfuehren(aktKey, curObj);
            }

            cnt++;
        } while (hasChanged || cnt > 12);


        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
        Console.WriteLine("Erg: " + cnt + " --- " + _instuctions["SHOVEL"][0].x + "," + _instuctions["SHOVEL"][0].y);
    }

    public static void SolveIt_2ndPart_failed()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long gesCnt = 0;
        _inputRaw = File.ReadAllLines(InputFile);
        //ParseInstructions();
        ParseInstructionsV2();

        //hier könnte es einen Fallstrick geben mit sich gegenseitig
        //ändernen Instruktionen, sodass es so aussieht als wenn immer was passiert
        var hasChanged = false;
        var cnt = 0;
        do
        {
            hasChanged = false;
            var alleKeys = _instuctions.Keys.ToList();

            for (int i = 0; i < _instuctions.Keys.Count; i++)
            {
                var aktKey = alleKeys[i];
                var curObj = _instuctions[aktKey];
                hasChanged |= OperationAusfuehren(aktKey, curObj);
            }

            cnt++;
        } while (hasChanged || cnt > 50);

        var allPoints = _instuctions
            .SelectMany(x => x.Value.Where(a => a.insType == InsType.Point).Select(a => (a.x, a.y))).ToList();


        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
        Console.WriteLine("Erg: " + cnt + " --- " + _instuctions["SHOVEL"][0].x + "," + _instuctions["SHOVEL"][0].y);
    }

    private static void ParseInstructionsV2()
    {
        foreach (var line in _inputRaw)
        {
            var insType = InsType.Point;
            var xPos = 0;
            var yPos = 0;
            var dependsOn1 = "";
            var dependsOn2 = "";
            var firstSplit = line.Split(" is ");
            if (firstSplit[1].StartsWith("at "))
            {
                var secondSplit = firstSplit[1].Replace("at ", "").Split(',');
                xPos = int.Parse(secondSplit[0]);
                yPos = int.Parse(secondSplit[1]);
            }
            else if (firstSplit[1].Contains(" from "))
            {
                var secondSplit = firstSplit[1].Split(" from ");
                dependsOn1 = secondSplit[1];
                var thirdSplit = secondSplit[0].Split(',');
                xPos = int.Parse(thirdSplit[0]);
                yPos = int.Parse(thirdSplit[1]);
                insType = InsType.Delta;
                //hier den inversen eintrag einfügen, weil immer von der linken seite aus versucht wird aufzuloesen, daher gingen informationen verloren
                if (!_instuctions.ContainsKey(dependsOn1)) _instuctions.Add(dependsOn1, []);
                _instuctions[dependsOn1].Add((insType, -1 * xPos, -1 * yPos, firstSplit[0], dependsOn2));
            }
            else if (firstSplit[1].StartsWith("between "))
            {
                var secondSplit = firstSplit[1].Replace("between ", "").Split(" and ");
                dependsOn1 = secondSplit[0];
                dependsOn2 = secondSplit[1];
                insType = InsType.Beetween;
                if (!_instuctions.ContainsKey(dependsOn1)) _instuctions.Add(dependsOn1, []);
                _instuctions[dependsOn1].Add((InsType.BeetweenUmgestellt, -1, -1, firstSplit[0], dependsOn2));
                if (!_instuctions.ContainsKey(dependsOn2)) _instuctions.Add(dependsOn2, []);
                _instuctions[dependsOn2].Add((InsType.BeetweenUmgestellt, -1, -1, firstSplit[0], dependsOn1));
                //firstSplit[0] = depOn1/2 + depOn2/2
                //depOn1 = 2*firstSplit[0] - depOn2
                //depOn2 = 2*firstSplit[0] - depOn1
            }

            if (!_instuctions.ContainsKey(firstSplit[0])) _instuctions.Add(firstSplit[0], []);
            _instuctions[firstSplit[0]].Add((insType, xPos, yPos, dependsOn1, dependsOn2));
        }
    }

    private static bool OperationAusfuehren(string aktKey,
        List<(InsType insType, int x, int y, string depOn1, string depOn2)> curObjList)
    {
        var retBool = false;
        for (int idx = 0; idx < curObjList.Count; idx++)
        {
            var curObj = curObjList[idx];
            switch (curObj.insType)
            {
                case InsType.Point:
                    break;
                case InsType.Delta:
                    if (_instuctions.ContainsKey(curObj.depOn1))
                    {
                        var depObj = _instuctions[curObj.depOn1].FirstOrDefault(x => x.insType == InsType.Point);
                        if (depObj.depOn1 != null)
                        {
                            var x = depObj.x + curObj.x;
                            var y = depObj.y + curObj.y;
                            _instuctions[aktKey][idx] = (InsType.Point, x, y, "", "");
                            retBool = true;
                        }
                    }
                    else
                    {
                        //_instuctions.Remove(aktKey);
                        continue;
                    }

                    break;
                case InsType.Beetween:
                    if (!_instuctions.ContainsKey(curObj.depOn1))
                    {
                        //_instuctions.Remove(aktKey);
                        continue;
                    }

                    if (!_instuctions.ContainsKey(curObj.depOn2))
                    {
                        //_instuctions.Remove(aktKey);
                        continue;
                    }

                    var depObj1 = _instuctions[curObj.depOn1].FirstOrDefault(x => x.insType == InsType.Point);
                    var depObj2 = _instuctions[curObj.depOn2].FirstOrDefault(x => x.insType == InsType.Point);
                    if ((depObj1.depOn1 != null) && (depObj2.depOn1 != null))
                    {
                        var x = (depObj2.x - depObj1.x) / 2 + depObj1.x;
                        var y = (depObj2.y - depObj1.y) / 2 + depObj1.y;
                        _instuctions[aktKey][idx] = (InsType.Point, x, y, "", "");
                        //_instuctions[curObj.depOn1].Add((InsType.BeetweenUmgestellt, x, y, curObj.depOn2, ""));
                        //_instuctions[curObj.depOn2].Add((InsType.BeetweenUmgestellt, x, y, curObj.depOn1, ""));
                        //aktKey = depOn1/2 + depOn2/2
                        //depOn1 = 2aktKey - depOn2
                        //depOn2 = 2aktKey - depOn1
                        retBool = true;
                    }

                    break;
                case InsType.BeetweenUmgestellt:
                    if (!_instuctions.ContainsKey(curObj.depOn1))
                    {
                        continue;
                    }

                    if (!_instuctions.ContainsKey(curObj.depOn2))
                    {
                        continue;
                    }

                    depObj1 = _instuctions[curObj.depOn1].FirstOrDefault(x => x.insType == InsType.Point);
                    depObj2 = _instuctions[curObj.depOn2].FirstOrDefault(x => x.insType == InsType.Point);
                    if ((depObj1.depOn1 != null) && (depObj2.depOn1 != null))
                    {
                        var x = 2 * depObj1.x - depObj2.x;
                        var y = 2 * depObj1.y - depObj2.y;
                        _instuctions[aktKey][idx] = (InsType.Point, x, y, "", "");
                    }

                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        return retBool;
    }

    private static void ParseInstructions()
    {
        foreach (var line in _inputRaw)
        {
            var insType = InsType.Point;
            var xPos = 0;
            var yPos = 0;
            var dependsOn1 = "";
            var dependsOn2 = "";
            var firstSplit = line.Split(" is ");
            if (firstSplit[1].StartsWith("at "))
            {
                var secondSplit = firstSplit[1].Replace("at ", "").Split(',');
                xPos = int.Parse(secondSplit[0]);
                yPos = int.Parse(secondSplit[1]);
            }
            else if (firstSplit[1].Contains(" from "))
            {
                var secondSplit = firstSplit[1].Split(" from ");
                dependsOn1 = secondSplit[1];
                var thirdSplit = secondSplit[0].Split(',');
                xPos = int.Parse(thirdSplit[0]);
                yPos = int.Parse(thirdSplit[1]);
                insType = InsType.Delta;
            }
            else if (firstSplit[1].StartsWith("between "))
            {
                var secondSplit = firstSplit[1].Replace("between ", "").Split(" and ");
                dependsOn1 = secondSplit[0];
                dependsOn2 = secondSplit[1];
                insType = InsType.Beetween;
            }

            if (!_instuctions.ContainsKey(firstSplit[0])) _instuctions.Add(firstSplit[0], []);
            _instuctions[firstSplit[0]].Add((insType, xPos, yPos, dependsOn1, dependsOn2));
        }
    }

    private static bool TryToFindConnection(string key1, List<string> breadcrump, string key2, int tiefe)
    {
        var retBool = false;
        if ((key1 == "") || (key2 == "")) return false;
        if (key1 == key2) return true;
        if (breadcrump.Contains(key1)) return false;
        if (tiefe > 20) return false;

        breadcrump.Add(key1);
        var listAktDeltaVerbindungen = new List<string>();
        if (_instuctions.ContainsKey(key1))
        {
            var filterInstructions = _instuctions[key1].Where(x => x.insType == InsType.Delta);
            listAktDeltaVerbindungen = filterInstructions.Select(a => a.depOn1).ToList();
        }

        if (listAktDeltaVerbindungen.Count > 1)
        {
            var stopStr = "";
        }

        foreach (var item in listAktDeltaVerbindungen)
        {
            retBool |= TryToFindConnection(item, breadcrump, key2, tiefe + 1);
        }

        return retBool;
    }

    public static void SolveIt_2ndPart_LGS()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long gesCnt = 0;
        _inputRaw = File.ReadAllLines(InputFile);
        ParseInstructions();
        GleichungsystemErzeugen();
    }

    public static void SolveIt_2ndPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long gesCnt = 0;
        _inputRaw = File.ReadAllLines(InputFile);
        ParseInstructionsV2();

        //hier könnte es einen Fallstrick geben mit sich gegenseitig
        //ändernen Instruktionen, sodass es so aussieht als wenn immer was passiert
        var hasChanged = false;
        var cnt = 0;
        do
        {
            hasChanged = false;
            var alleKeys = _instuctions.Keys.ToList();

            for (int i = 0; i < _instuctions.Keys.Count; i++)
            {
                var aktKey = alleKeys[i];
                var curObj = _instuctions[aktKey];
                hasChanged |= OperationAusfuehren(aktKey, curObj);
            }

            cnt++;
        } while (hasChanged || cnt > 12);

        //FJHCNW
        //Ansatz:
        //Between: a = b/2+c/2 
        //Prüfen ob in den Beetween-Verbindungen mind. 1 Point ist
        //Fall 1 Point: Prüfen ob die verbleibenden IDs in Delta zusammenhang stehen -> wichtig hier auch Delta-Ketten Transitivität prüfen, also ob man am Ende der Kette a nach b, b nach c oder a nach c
        //falls ja: Formel subsituieren dann hat an 1 Punkt und eine unbekannte
        //falle nein: übergehen
        //Fall 2 Punkte, den dritten erreichnen, ggf mit Umformen, a = b/2+c/2 -> je je unbekannter position vorgefertige Formeln
        var fall1Cnt = 0;
        foreach (var kvp in _instuctions)
        {
            var isBetween = false;
            var isPoint = false;
            var existsReferenzPunkt = false;
            var betweemIds = "";
            foreach (var curObj in kvp.Value)
            {
                if (curObj.insType == InsType.Beetween) isBetween = true;
                if (curObj.insType == InsType.Point) isPoint = true;
                if (isBetween)
                {
                    betweemIds += curObj.depOn1 + " " + curObj.depOn1;
                    var breadcrump = new List<string>();
                    var isCOnnected = TryToFindConnection(curObj.depOn1, breadcrump, curObj.depOn2, 0);
                    if (isCOnnected)
                    {
                        Console.WriteLine("Connected" + breadcrump.Count);
                    }

                    isCOnnected = TryToFindConnection(kvp.Key, breadcrump, curObj.depOn1, 0);
                    if (isCOnnected)
                    {
                        Console.WriteLine("Connected" + breadcrump.Count);
                    }

                    isCOnnected = TryToFindConnection(kvp.Key, breadcrump, curObj.depOn2, 0);
                    if (isCOnnected)
                    {
                        Console.WriteLine("Connected" + breadcrump.Count);
                    }

                    if (_instuctions.ContainsKey(curObj.depOn1))
                    {
                        var depObj1 = _instuctions[curObj.depOn1].FirstOrDefault(x => x.insType == InsType.Point);
                        if (depObj1.depOn1 != null)
                        {
                            existsReferenzPunkt = true;
                        }
                    }

                    if (_instuctions.ContainsKey(curObj.depOn2))
                    {
                        var depObj2 = _instuctions[curObj.depOn2].FirstOrDefault(x => x.insType == InsType.Point);
                        if (depObj2.depOn1 != null)
                        {
                            existsReferenzPunkt = true;
                        }
                    }
                }
            }

            if (isBetween && isPoint)
            {
                fall1Cnt++;
                Console.WriteLine(
                    $"{fall1Cnt}: {kvp.Key} - Beetween und Punkt ({existsReferenzPunkt}) - Betweencnt: {kvp.Value.Count(a => a.insType == InsType.Beetween)} - BetweenIdsOhnePunkt: {betweemIds}");
            }
        }


        var allPoints = _instuctions
            .SelectMany(x => x.Value.Where(a => a.insType == InsType.Point).Select(a => (a.x, a.y))).ToList();
        Console.WriteLine("Punkteanzahl: " + allPoints.Count + " Anzahl Durchläufe: " + cnt);

        PrintPunkte(allPoints);


        /*using var image2 = new Image<Rgba32>(400, 300);
        for (int y = 0; y < image2.Height; y++)
        {
            for (int x = 0; x < image2.Width; x++)
            {
                image2[x, y] = new Rgba32(255, 123, 22, 255); // Komplett Orange
            }
        }

        image2.SaveAsPng("orange.png");*/

        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
        Console.WriteLine("Erg: " + cnt + " --- " + _instuctions["SHOVEL"][0].x + "," + _instuctions["SHOVEL"][0].y);
    }

    private static void PrintPunkte(List<(int x, int y)> allPoints)
    {
        var alleX = allPoints.Select(a => a.x).ToArray();
        var alleY = allPoints.Select(a => a.y).ToArray();
        Array.Sort(alleX);
        Array.Sort(alleY);
        var curX = alleX[0];
        var listDx = new List<int>();
        for (int i = 1; i < alleX.Length; i++)
        {
            curX = alleX[i] - curX;
            listDx.Add(curX);
            curX = alleX[i];
        }

        var arrayDx = listDx.ToArray();
        Array.Sort(arrayDx);

        var leftXBorder = alleX[0];
        var rightXBorder = alleX[^1];
        var topBorder = alleY[0];
        var bottomBorder = alleY[^1];
        var mapDimX = rightXBorder - leftXBorder + 1;
        var mapDimY = bottomBorder - topBorder + 1;
        bool[,] _map = new bool[mapDimX, mapDimY];
        foreach (var punkt in allPoints)
        {
            _map[punkt.x - leftXBorder, punkt.y - topBorder] = true;
        }

        using var image = new Image<Rgba32>(mapDimX, mapDimY);
        //DrawLine(image, 100, 100, 1000, 1000, 0, mapDimX, new Rgba32(255, 40, 180, 255));
        //DrawLine(image, 1000, 1000, 200, 130, 0, mapDimX, new Rgba32(255, 40, 70, 255));

        for (int y = 1; y < mapDimY - 1; y++)
        {
            //var colStr = "";
            for (int x = 1; x < mapDimX - 1; x++)
            {
                if (_map[x, y])
                {
                    image[x, y] = new Rgba32(255, 123, 22, 255);
                    image[x + 1, y] = new Rgba32(255, 123, 22, 255);
                    image[x - 1, y] = new Rgba32(255, 123, 22, 255);
                    image[x, y - 1] = new Rgba32(255, 123, 22, 255);
                    image[x + 1, y - 1] = new Rgba32(255, 123, 22, 255);
                    image[x - 1, y - 1] = new Rgba32(255, 123, 22, 255);
                    image[x, y + 1] = new Rgba32(255, 123, 22, 255);
                    image[x + 1, y + 1] = new Rgba32(255, 123, 22, 255);
                    image[x - 1, y + 1] = new Rgba32(255, 123, 22, 255);

                    //colStr += "#";
                    if (_map[x + 1, y - 1] && _map[x + 1, y + 1] && _map[x - 1, y - 1] && _map[x - 1, y + 1])
                    {
                        var stopStr = "";
                    }

                    if (_map[x + 2, y - 2] && _map[x + 2, y + 2] && _map[x - 2, y - 2] && _map[x - 2, y + 2])
                    {
                        var stopStr = "";
                    }

                    if (_map[x, y - 1] && _map[x, y + 1] && _map[x - 1, y] && _map[x + 1, y])
                    {
                        var stopStr = "";
                    }
                }
                else
                {
                    //colStr += " ";
                }
            }
            //File.AppendAllText("output.txt", colStr + Environment.NewLine);
        }

        var dictDiagonalpunkte = FindDiagonalPunkteAndDrawLines(allPoints, leftXBorder, topBorder, image);
        foreach (var punkt in dictDiagonalpunkte)
        {
            if (punkt.Value.Count > 1)
            {
                //DrawLine(image, punkt.Key.x - leftXBorder, punkt.Key.y - topBorder, punkt.Value.First().x - leftXBorder, punkt.Value.First().y - topBorder, 0, mapDimX, new Rgba32(255, 40, 180, 255));
                DrawLine(image, punkt.Key.x - leftXBorder, punkt.Key.y - topBorder, punkt.Value.First().x - leftXBorder,
                    punkt.Value.First().y - topBorder, 0, 0, new Rgba32(255, 40, 180, 255));
            }
        }

        image.SaveAsPng("ausgabe.png");
    }

    private static void GleichungsystemErzeugen()
    {
        var gleichungen = BuildGleichungsystem();
        //var sortedGleichungenX = GaussEliminationsHelper.SortMatrixGleichungen(gleichungen.gleichungenX);
        //var sortedGleichungenY = GaussEliminationsHelper.SortMatrixGleichungen(gleichungen.gleichungenY);
        //Console.WriteLine("---SORT-X--");
        //GaussEliminationsHelper.PrintGleichungsMatrix(sortedGleichungenX);
        //Console.WriteLine("---SORT-Y--");
        //GaussEliminationsHelper.PrintGleichungsMatrix(sortedGleichungenY);
        var eleminierteGleichungenX = GaussEliminationsHelper.GaussEliminationV2(gleichungen.gleichungenX);
        var eleminierteGleichungenY = GaussEliminationsHelper.GaussEliminationV2(gleichungen.gleichungenY);
        Console.WriteLine("---ELEM-X--");
        //GaussEliminationsHelper.PrintGleichungsMatrix(eleminierteGleichungenX);
        Console.WriteLine("---ELEM-Y--");
        //GaussEliminationsHelper.PrintGleichungsMatrix(eleminierteGleichungenY);
        var loesungsVektorX = LoeseGleichungssystem(eleminierteGleichungenX);
        var loesungsVektorY = LoeseGleichungssystem(eleminierteGleichungenY);
        //Lösung Beispiel: 10185,13797
        //echte Lösung 17179,18476
        var loesungXX = loesungsVektorX[_keySpalenZuordnung["X"]];
        var loesungXY = loesungsVektorY[_keySpalenZuordnung["X"]];
        var punktliste = BildePunktListe(loesungsVektorX, loesungsVektorY);
        Console.WriteLine($"X: {loesungXX},{loesungXY}");
        Console.WriteLine("Anzahl Punkte: " + punktliste.Count);
        
        var stopStr = "";
    }

    private static List<(long x, long y)> BildePunktListe(List<long> loesungsVektorX, List<long> loesungsVektorY)
    {
        var punkte = new List<(long, long)>();
        foreach (var tmpEntry in _keySpalenZuordnung)
        {
            if ((loesungsVektorX[tmpEntry.Value] != -1) && (loesungsVektorY[tmpEntry.Value] != -1))
            {
                //Console.WriteLine($"{tmpEntry.Key}: {loesungsVektorX[tmpEntry.Value]}, {loesungsVektorY[tmpEntry.Value]}");
                punkte.Add((loesungsVektorX[tmpEntry.Value], loesungsVektorY[tmpEntry.Value]));
            }
        }

        return punkte;
    }

    private static List<long> LoeseGleichungssystem(long[,] gleichungen)
    {
        var listLoesungsVerktor = new List<long>();
        var zeilenAnz = gleichungen.GetLength(1);
        var spaltenAnz = gleichungen.GetLength(0);
        for (int i = 0; i < spaltenAnz; i++)
        {
            listLoesungsVerktor.Add(-1);
        }

        var found = false;
        do
        {
            found = false;
            for (int y = 0; y < zeilenAnz; y++)
            {
                var posToSolve = FindSpaltePossibleToSolve(y, spaltenAnz, listLoesungsVerktor, ref gleichungen);
                if (posToSolve != -1)
                {
                    found = true;
                    LoeseZeileAuf(y, posToSolve, spaltenAnz, ref listLoesungsVerktor, ref gleichungen);
                }
            }

            var stopStr = "";
        } while (found);

        var bla = listLoesungsVerktor.Where(a => a != -1).ToList();
        var resultShovel = listLoesungsVerktor[_keySpalenZuordnung["SHOVEL"]];
        //var resultX = listLoesungsVerktor[_keySpalenZuordnung["X"]];
        Console.WriteLine("Lösung: " + resultShovel);
        return listLoesungsVerktor;
    }

    private static void LoeseZeileAuf(int zeile, int posToSolve, int spaltenAnz, ref List<long> listLoesungsVerktor,
        ref long[,] gleichungen)
    {
        var aktuellerWert = gleichungen[spaltenAnz - 1, zeile];
        if (aktuellerWert == 20820)
        {
            var stasdasd = "";
        }

        for (int x = 0; x < spaltenAnz - 1; x++)
        {
            if (x != posToSolve)
            {
                if (listLoesungsVerktor[x] != -1)
                {
                    aktuellerWert -= gleichungen[x, zeile] * listLoesungsVerktor[x];
                }
            }
        }

        //er findet hier einige, aber scheinbar reichts für das X daher decimal nicht notwendig
        //ST: für nächstes mal wenn LSG gebrauht wird auf decimal umstellen und in die zentrale Klasse schoeben!!
        if (aktuellerWert % gleichungen[posToSolve, zeile] != 0)
            Console.WriteLine($"Nicht ganzzahlig: Zeile {zeile}, Spalte {posToSolve}");
        aktuellerWert /= gleichungen[posToSolve, zeile];

        listLoesungsVerktor[posToSolve] = aktuellerWert;
    }

    private static int FindSpaltePossibleToSolve(int y, int spaltenAnz, List<long> listLoesungsVerktor,
        ref long[,] gleichungen)
    {
        int foundX = -1;
        for (int x = 0; x < spaltenAnz - 1; x++)
        {
            if (gleichungen[x, y] == 0) continue;
            if (listLoesungsVerktor[x] != -1) continue; //es gibt hier schon eine Lösung an dieser Spalte
            if (foundX == -1)
            {
                foundX = x;
            }
            else
            {
                return -1;
            }
        }

        return foundX;
    }

    private static (long[,] gleichungenX, long[,] gleichungenY) BuildGleichungsystem()
    {
        long[,] gleichungenX;
        long[,] gleichungenY;
        var spaltenPosition = 0;
        var gesPos = 0;
        foreach (var instr in _instuctions)
        {
            if (!_keySpalenZuordnung.ContainsKey(instr.Key))
            {
                _keySpalenZuordnung.Add(instr.Key, spaltenPosition);
                spaltenPosition++;
            }

            foreach (var innerIns in instr.Value)
            {
                gesPos++;
                if (!string.IsNullOrEmpty(innerIns.depOn1) && !_keySpalenZuordnung.ContainsKey(innerIns.depOn1))
                {
                    _keySpalenZuordnung.Add(innerIns.depOn1, spaltenPosition);
                    spaltenPosition++;
                }

                if (!string.IsNullOrEmpty(innerIns.depOn2) && !_keySpalenZuordnung.ContainsKey(innerIns.depOn2))
                {
                    _keySpalenZuordnung.Add(innerIns.depOn2, spaltenPosition);
                    spaltenPosition++;
                }
            }
        }

        //erstmal isoliert x betrachten
        gleichungenX = new long[_keySpalenZuordnung.Count + 1, gesPos];
        var posKonstante = _keySpalenZuordnung.Count;
        var zeile = 0;
        foreach (var insEntry in _instuctions)
        {
            foreach (var instr in insEntry.Value)
            {
                switch (instr.insType)
                {
                    case InsType.Point: //x = 12 
                        gleichungenX[posKonstante, zeile] = instr.x;
                        gleichungenX[_keySpalenZuordnung[insEntry.Key], zeile] = 1;
                        break;
                    case InsType.Delta: //C is -91,+60 from D -> C = 1*D -91 -> 1*C -1*D = -91
                        gleichungenX[posKonstante, zeile] = instr.x;
                        gleichungenX[_keySpalenZuordnung[insEntry.Key], zeile] = 1;
                        gleichungenX[_keySpalenZuordnung[instr.depOn1], zeile] = -1;
                        break;
                    case InsType.Beetween:
                        // c = a between b -> c = a/2 + b/2 -> 2c = a + b -> a + b - 2c = 0
                        gleichungenX[posKonstante, zeile] = 0;
                        gleichungenX[_keySpalenZuordnung[insEntry.Key], zeile] = -2;
                        gleichungenX[_keySpalenZuordnung[instr.depOn1], zeile] = 1;
                        gleichungenX[_keySpalenZuordnung[instr.depOn2], zeile] = 1;
                        break;
                    case InsType.BeetweenUmgestellt:
                        //hier nicht verwendet
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                zeile++;
            }
        } //erstmal isoliert y betrachten

        gleichungenY = new long[_keySpalenZuordnung.Count + 1, gesPos];
        posKonstante = _keySpalenZuordnung.Count;
        zeile = 0;
        foreach (var insEntry in _instuctions)
        {
            foreach (var instr in insEntry.Value)
            {
                switch (instr.insType)
                {
                    case InsType.Point: //y = 12 
                        gleichungenY[posKonstante, zeile] = instr.y;
                        gleichungenY[_keySpalenZuordnung[insEntry.Key], zeile] = 1;
                        break;
                    case InsType.Delta: //C is -91,+60 from D -> C = 1*D -91 -> 1*C -1*D = -91
                        gleichungenY[posKonstante, zeile] = instr.y;
                        gleichungenY[_keySpalenZuordnung[insEntry.Key], zeile] = 1;
                        gleichungenY[_keySpalenZuordnung[instr.depOn1], zeile] = -1;
                        break;
                    case InsType.Beetween:
                        // c = a between b -> c = a/2 + b/2 -> 2c = a + b -> a + b - 2c = 0
                        gleichungenY[posKonstante, zeile] = 0;
                        gleichungenY[_keySpalenZuordnung[insEntry.Key], zeile] = -2;
                        gleichungenY[_keySpalenZuordnung[instr.depOn1], zeile] = 1;
                        gleichungenY[_keySpalenZuordnung[instr.depOn2], zeile] = 1;
                        break;
                    case InsType.BeetweenUmgestellt:
                        //hier nicht verwendet
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                zeile++;
            }
        }

        return (gleichungenX, gleichungenY);
    }

    private static Dictionary<(int x, int y), List<(int x, int y)>> FindDiagonalPunkteAndDrawLines(
        List<(int x, int y)> allPoints, int leftXBorder, int topBorder,
        Image<Rgba32> image)
    {
        var dictDiagonalpunkte = new Dictionary<(int x, int y), List<(int x, int y)>>();
        foreach (var startPunkt in allPoints)
        {
            foreach (var innerPunkt in allPoints)
            {
                var dx = innerPunkt.x - startPunkt.x;
                var dy = innerPunkt.y - startPunkt.y;
                if ((dx != 0) && (dy != 0))
                {
                    if (((dx < 0) && (dy > 0)) || ((dx > 0) && (dy < 0))) //diagonale y=x
                    {
                        if (Math.Abs(dx) == Math.Abs(dy))
                        {
                            if (!dictDiagonalpunkte.ContainsKey(startPunkt)) dictDiagonalpunkte.Add(startPunkt, []);
                            if (!dictDiagonalpunkte[startPunkt].Contains(innerPunkt))
                                dictDiagonalpunkte[startPunkt].Add(innerPunkt);
                        }
                    }

                    if (((dx < 0) && (dy < 0)) || ((dx > 0) && (dy > 0))) //diagonale y=-x
                    {
                        if (Math.Abs(dx) == Math.Abs(dy))
                        {
                            if (!dictDiagonalpunkte.ContainsKey(startPunkt)) dictDiagonalpunkte.Add(startPunkt, []);
                            if (!dictDiagonalpunkte[startPunkt].Contains(innerPunkt))
                                dictDiagonalpunkte[startPunkt].Add(innerPunkt);
                        }
                    }
                }
            }
        }

        return dictDiagonalpunkte;
    }

    private static void DrawLine(Image<Rgba32> image, int x1, int y1, int x2, int y2, int startX, int endeX,
        Rgba32 rgba32)
    {
        if (x1 < x2)
        {
            DrawLineDoIt(image, x1, y1, x2, y2, startX, endeX, rgba32);
        }
        else
        {
            DrawLineDoIt(image, x2, y2, x1, y1, startX, endeX, rgba32);
        }
    }

    private static void DrawLineDoIt(Image<Rgba32> image, int x1, int y1, int x2, int y2, int startX, int endeX,
        Rgba32 rgba32)
    {
        var m = ((decimal)y2 - y1) / (x2 - x1);
        var c = y1 - m * x1;
        if (endeX > 0)
        {
            x2 = endeX - 5;
            x1 = 5;
        }

        for (int x = x1; x < x2; x++)
        {
            var y = m * x + c;
            if ((y < image.Height - 5) && (y > 5))
            {
                image[x, (int)y] = rgba32;
                image[x + 1, (int)y] = rgba32;
                image[x + 2, (int)y] = rgba32;
            }
        }
    }
}