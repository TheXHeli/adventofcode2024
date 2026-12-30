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

namespace AdventOfCode.Year_2026.Day11;

enum BefehlsTyp
{
    AccPlusValue,
    ValueMinusAcc
}

enum BedingungTyp
{
    Kleiner,
    Grosser,
    Keine
}

internal record RangeItem
{
    public long Min { get; set; }
    public long Max { get; set; }
}

public static class Solver
{
    const string InputFile = "Year_2026/inputs/day11_1.txt";
    private static string[] _inputRaw;
    private static List<long> _globInputResults = new List<long>();
    private static Dictionary<long, bool> _globInputDict = new Dictionary<long, bool>();
    private static long _globCnt = 0;

    private static List<(BefehlsTyp befehlsTyp, long valuecalc, BedingungTyp bedingungsTyp, long valuebed)> _befehle =
        [];

    public static void SolveIt_1stPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long gesProdukt = 0;
        _inputRaw = File.ReadAllLines(InputFile);
        ParseInput();
        var erg = BefehleAusfuehren(2026);

        Console.WriteLine(erg);
        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
    }

    public static void SolveIt_2ndPart()
    {
        var stopW = new Stopwatch();
        stopW.Start();
        long gesProdukt = 0;
        _inputRaw = File.ReadAllLines(InputFile);
        ParseInput();
        var erg = BefehleAusfuehren(415);
        //BefehleRuckewaertsAbwickelnRekursiv(2026, 0);
        //BefehleRuckewaertsAbwickeln();
        BefehleRuckewaertsBereiche();
        //Console.WriteLine("Ergebnis: " + _globInputDict.Count);

        Console.WriteLine(erg);
        stopW.Stop();
        Console.WriteLine(stopW.Elapsed);
    }

    private static void BefehleRuckewaertsBereiche()
    {
        //var tmpRangeItem = new RangeItem { Min = 30, Max = 100 };
        //var tmpRangeItem = new RangeItem { Min = 90, Max = 95 };
        //var tmpRangeItem = new RangeItem { Min = 95, Max = 115 };
        //var tmpRangeItem = new RangeItem { Min = 105, Max = 115 };
        //var inputRangeArr = CalculateInputsForSingleOutputRangeVersion(tmpRangeItem, _befehle[0]);
        //var mergedRanges = MergeArrayOfRanges(inputRangeArr);

        var resultList = new List<RangeItem>();
        resultList.Add(new RangeItem { Min = 2026, Max = 2026 });
        for (int i = _befehle.Count - 1; i >= 0; i--)
        {
            var tmpList = new List<RangeItem>();
            foreach (var outputElem in resultList)
            {
                var inputRangeArr = CalculateInputsForSingleOutputRangeVersion(outputElem, _befehle[i]);
                tmpList.AddRange(inputRangeArr);
            }

            resultList = MergeArrayOfRanges(tmpList);
            Console.WriteLine("Anzahl Ranges: " + resultList.Count + " i=" + i);
        }

        long anzahlIds = 0;
        foreach (var tmpRangeItem in resultList)
        {
            anzahlIds += tmpRangeItem.Max - tmpRangeItem.Min + 1;
        }

        Console.WriteLine("Ergebnis: " + anzahlIds);
    }

    private static List<RangeItem> MergeArrayOfRanges(List<RangeItem> inputRangeArr)
    {
        if (inputRangeArr.Count == 0) return [];
        var retVal = new List<RangeItem>();
        var elemDistanzListe = new PriorityQueue<RangeItem, long>();
        foreach (var tmpEntry in inputRangeArr)
        {
            elemDistanzListe.Enqueue(tmpEntry, tmpEntry.Min);
        }

        RangeItem lastRangeItem = elemDistanzListe.Dequeue();
        while (elemDistanzListe.TryDequeue(out var nextRangeItem, out long curMinValue))
        {
            // 0-100 & 101-444
            //+1, damit auch nebeneinandere liegende Bereiche gemerged werden
            if (nextRangeItem.Min <= lastRangeItem.Max + 1)
            {
                lastRangeItem = new RangeItem { Min = lastRangeItem.Min, Max = nextRangeItem.Max };
            }
            else
            {
                retVal.Add(lastRangeItem);
                lastRangeItem = nextRangeItem;
            }
        }

        retVal.Add(lastRangeItem);

        return retVal;
    }

    private static List<RangeItem> CalculateInputsForSingleOutputRangeVersion(RangeItem outputRange,
        (BefehlsTyp befehlsTyp, long valuecalc, BedingungTyp bedingungsTyp, long valuebed) befehl)
    {
        var retVal = new List<RangeItem>();
        if (befehl.bedingungsTyp == BedingungTyp.Keine)
        {
            retVal.Add(CalcInputIgnoreBedingungRangeVersion(outputRange, befehl.befehlsTyp, befehl.valuecalc));
        }
        else
        {
            //acc = acc + -10 if acc < 100
            if (befehl.bedingungsTyp == BedingungTyp.Kleiner)
            {
                var berechneterInput =
                    CalcInputIgnoreBedingungRangeVersion(outputRange, befehl.befehlsTyp, befehl.valuecalc);
                if (berechneterInput.Max >=
                    befehl.valuebed) //Bei kleiner darf das input(max) nicht über dem < Wert sein
                {
                    berechneterInput.Max = befehl.valuebed - 1;
                }

                //Falls Max Min überholt wäre das nicht mehr gültig, Min wurde ja vorher sauber berechnet
                if (berechneterInput.Min <= berechneterInput.Max)
                {
                    retVal.Add(berechneterInput);
                }

                //jetzt noch den Range unter befehl.valuebed direk ins ergebnis aufnehmen (an der Bedinung vorbeileiten)
                var tmpRangeItem = new RangeItem { Min = outputRange.Min, Max = outputRange.Max };
                if (tmpRangeItem.Min < befehl.valuebed)
                {
                    tmpRangeItem.Min = befehl.valuebed;
                }

                if (tmpRangeItem.Min <= tmpRangeItem.Max)
                {
                    retVal.Add(tmpRangeItem);
                }
            }

            //fertig:
            if (befehl.bedingungsTyp == BedingungTyp.Grosser)
            {
                var berechneterInput =
                    CalcInputIgnoreBedingungRangeVersion(outputRange, befehl.befehlsTyp, befehl.valuecalc);
                if (berechneterInput.Min <=
                    befehl.valuebed) //Bei groesser darf das input(min) nicht unter dem > Wert sein
                {
                    berechneterInput.Min = befehl.valuebed + 1;
                }

                //Falls Min Max überholt wäre das nicht mehr gültig, Max wurde ja vorher sauber berechnet
                if (berechneterInput.Max >= berechneterInput.Min)
                {
                    retVal.Add(berechneterInput);
                }

                //jetzt noch den Range unter befehl.valuebed direk ins ergebnis aufnehmen (an der Bedinung vorbeileiten)
                var tmpRangeItem = new RangeItem { Min = outputRange.Min, Max = outputRange.Max };
                if (tmpRangeItem.Max > befehl.valuebed)
                {
                    tmpRangeItem.Max = befehl.valuebed;
                }

                if (tmpRangeItem.Max >= tmpRangeItem.Min)
                {
                    retVal.Add(tmpRangeItem);
                }
            }
        }

        return retVal;
    }

    private static RangeItem CalcInputIgnoreBedingungRangeVersion(RangeItem outputRange, BefehlsTyp befehlsTyp,
        long valueCalc)
    {
        var retval = new RangeItem();
        if (befehlsTyp == BefehlsTyp.AccPlusValue)
            retval = new RangeItem { Min = outputRange.Min - valueCalc, Max = outputRange.Max - valueCalc };
        if (befehlsTyp == BefehlsTyp.ValueMinusAcc)
            retval = new RangeItem { Min = valueCalc - outputRange.Min, Max = valueCalc - outputRange.Max };

        if (retval.Min > retval.Max)
        {
            retval = new RangeItem { Min = retval.Max, Max = retval.Min };
        }

        return retval;
    }


    private static void BefehleRuckewaertsAbwickeln()
    {
        var outPutList = new List<long>();
        outPutList.Add(2026);
        //var input = CalculateInputsForSingleOutput(2381, _befehle[7]);
        for (int i = _befehle.Count - 1; i >= 0; i--)
        {
            //Console.WriteLine("Pos: " + i + " outputmenge: " + outPutList.Count);
            var tmpList = new List<long>();
            foreach (var outputElement in outPutList)
            {
                tmpList.AddRange(CalculateInputsForSingleOutput(outputElement, _befehle[i]));
            }

            tmpList.Sort();
            Console.WriteLine(string.Join(',', tmpList));
            outPutList = tmpList.Distinct().ToList();
        }

        Console.WriteLine("Ergebnis: " + outPutList.Count);
    }

    private static void BefehleRuckewaertsAbwickelnRekursiv(long output, int tiefe)
    {
        var curIdex = _befehle.Count - tiefe - 1;
        if (curIdex < 0)
        {
            //if (!_globInputDict.ContainsKey(output)) _globInputDict.Add(output, true);
            //if (_globInputDict.Count % 1000000 == 0) Console.WriteLine("Results: " + _globInputDict.Count);
            _globCnt++;
            if (_globCnt % 1000000 == 0) Console.WriteLine("Results: " + _globCnt / 1000000 + " Millionen");
            return;
        }

        var tmpInputList = CalculateInputsForSingleOutput(output, _befehle[curIdex]);
        if (tiefe < 85)
        {
            Console.WriteLine("Tiefe: " + tiefe + " CurOutputsToEval: ");
        }


        foreach (var nextOutput in tmpInputList)
        {
            BefehleRuckewaertsAbwickelnRekursiv(nextOutput, tiefe + 1);
        }
    }

    private static List<long> CalculateInputsForSingleOutput(long output,
        (BefehlsTyp befehlsTyp, long valuecalc, BedingungTyp bedingungTyp, long valuebed) befehl)
    {
        var retVal = new List<long>();
        if (befehl.bedingungTyp == BedingungTyp.Keine)
        {
            retVal.Add(CalcInputIgnoreBedingung(output, befehl.befehlsTyp, befehl.valuecalc));
        }
        else
        {
            //acc = 4769 - acc if acc < 2385
            if (befehl.bedingungTyp == BedingungTyp.Kleiner)
            {
                var berechneterInput = CalcInputIgnoreBedingung(output, befehl.befehlsTyp, befehl.valuecalc);
                if (berechneterInput < befehl.valuebed)
                {
                    retVal.Add(berechneterInput);
                }

                if (output >= befehl.valuebed)
                {
                    retVal.Add(output);
                }
            }

            //acc = acc + 1 if acc > 2380
            //in 2380 -> out 2380
            //in 2381 -> out 2382
            //in n.e. -> out 2381  ? -> Sackgasse evtl. abbruch des Versuches in diesem Strang (für diesen Output)
            if (befehl.bedingungTyp == BedingungTyp.Grosser)
            {
                var berechneterInput = CalcInputIgnoreBedingung(output, befehl.befehlsTyp, befehl.valuecalc);
                if (berechneterInput > befehl.valuebed)
                {
                    retVal.Add(berechneterInput);
                }

                if (output <= befehl.valuebed)
                {
                    retVal.Add(output);
                }
            }
        }

        return retVal;
    }

    private static long CalcInputIgnoreBedingung(long output, BefehlsTyp befehlsTyp, long valueCalc)
    {
        //out = inn + -359 -> out - -359 = inn
        if (befehlsTyp == BefehlsTyp.AccPlusValue) return (output - valueCalc);
        //out = 3937 - inn -> inn = -out + 3937
        if (befehlsTyp == BefehlsTyp.ValueMinusAcc) return (valueCalc - output);

        throw new ArgumentException();
    }


    private static long BefehleAusfuehren(long start)
    {
        long curAcc = start;
        checked
        {
            foreach (var befehl in _befehle)
            {
                if (befehl.bedingungsTyp != BedingungTyp.Keine)
                {
                    if (befehl.bedingungsTyp == BedingungTyp.Grosser)
                    {
                        if (curAcc <= befehl.valuebed) continue;
                    }
                    else
                    {
                        if (curAcc >= befehl.valuebed) continue;
                    }
                }

                switch (befehl.befehlsTyp)
                {
                    case BefehlsTyp.AccPlusValue:
                        curAcc += befehl.valuecalc;
                        break;
                    case BefehlsTyp.ValueMinusAcc:
                        curAcc = befehl.valuecalc - curAcc;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }


        return curAcc;
    }

    private static void ParseInput()
    {
        foreach (var line in _inputRaw)
        {
            long valueCalc = 0;
            long valueBedingung = 0;
            BedingungTyp bedingung = BedingungTyp.Keine;

            //acc = acc + -1 if acc < 2384
            var tmpStr = line.Replace("acc = ", "");
            var grobSplit = tmpStr.Split(" if acc ");
            if (grobSplit.Length == 2)
            {
                var tmpstr2 = grobSplit[1];
                if (tmpstr2.StartsWith("<")) bedingung = BedingungTyp.Kleiner;
                if (tmpstr2.StartsWith(">")) bedingung = BedingungTyp.Grosser;
                tmpstr2 = grobSplit[1].Replace("< ", "").Replace("> ", "");
                valueBedingung = long.Parse(tmpstr2);
            }

            if (grobSplit[0].StartsWith("acc"))
            {
                var tmpstr2 = grobSplit[0].Replace("acc + ", "");
                valueCalc = long.Parse(tmpstr2);
                _befehle.Add((BefehlsTyp.AccPlusValue, valueCalc, bedingung, valueBedingung));
            }
            else
            {
                var tmpstr2 = grobSplit[0].Replace(" - acc", "");
                valueCalc = long.Parse(tmpstr2);
                _befehle.Add((BefehlsTyp.ValueMinusAcc, valueCalc, bedingung, valueBedingung));
            }
        }
    }
}