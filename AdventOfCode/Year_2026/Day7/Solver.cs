using System.Diagnostics;
using System.Dynamic;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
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

        //Ansatz:
        //Prüfen ob in den Beetween-Verbindungen mind. 1 Point ist
        //Fall 1 Point: Prüfen ob die verbleibenden IDs in Delta zusammenhang stehen,
        //falls ja: Formel subsituieren dann hat an 1 Punkt und eine unbekannte
        //falle nein: übergehen
        //Fall 2 Punkte, den dritten erreichnen, ggf mit Umformen, a = b/2+c/2 -> je je unbekannter position vorgefertige Formeln
        var fall1Cnt = 0;
        foreach (var kvp in _instuctions)
        {
            var isBetween = false;
            var isPoint = false;
            var existsReferenzPunkt = false;
            foreach (var curObj in kvp.Value)
            {
                if (curObj.insType == InsType.Beetween) isBetween = true;
                if (curObj.insType == InsType.Point) isPoint = true;
                if (isBetween)
                {
                    if (_instuctions.ContainsKey(curObj.depOn1))
                    {
                        var depObj1 = _instuctions[curObj.depOn1].FirstOrDefault(x => x.insType == InsType.Point);
                        if (depObj1.depOn1 != null) existsReferenzPunkt = true;
                    }
                    if (_instuctions.ContainsKey(curObj.depOn2))
                    {
                        var depObj2 = _instuctions[curObj.depOn2].FirstOrDefault(x => x.insType == InsType.Point);
                        if (depObj2.depOn1 != null) existsReferenzPunkt = true;
                    }
                }
            }

            if (isBetween)
            {
                fall1Cnt++;
                Console.WriteLine($"{fall1Cnt}: {kvp.Key} - Beetween und Punkt ({existsReferenzPunkt})");
            }
        }


        var allPoints = _instuctions
            .SelectMany(x => x.Value.Where(a => a.insType == InsType.Point).Select(a => (a.x, a.y))).ToList();
        Console.WriteLine(allPoints.Count);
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

        //using var image = new Image<Rgba32>(mapDimX, mapDimY);
        for (int y = 1; y < mapDimY - 1; y++)
        {
            //var colStr = "";
            for (int x = 1; x < mapDimX - 1; x++)
            {
                if (_map[x, y])
                {
                    /*image[x, y] = new Rgba32(255, 123, 22, 255);
                    image[x + 1, y] = new Rgba32(255, 123, 22, 255);
                    image[x - 1, y] = new Rgba32(255, 123, 22, 255);
                    image[x, y - 1] = new Rgba32(255, 123, 22, 255);
                    image[x + 1, y - 1] = new Rgba32(255, 123, 22, 255);
                    image[x - 1, y - 1] = new Rgba32(255, 123, 22, 255);
                    image[x, y + 1] = new Rgba32(255, 123, 22, 255);
                    image[x + 1, y + 1] = new Rgba32(255, 123, 22, 255);
                    image[x - 1, y + 1] = new Rgba32(255, 123, 22, 255);*/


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

        //image.SaveAsPng("ausgabe.png");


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
}