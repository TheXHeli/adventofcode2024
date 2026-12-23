namespace AdventOfCode.Common;

public static class GaussEliminationsHelper
{
    public static long[,] GaussEliminationV2(long[,] gleichungen) //jetzt neu in beide Richtungen, was ein krampf
    {
        var dimX = gleichungen.GetLength(0);
        var dimY = gleichungen.GetLength(1);
        var pivotZeile = 0;

        for (int x = 0; x < dimX - 1; x++)
        {
            if (pivotZeile >= dimY) break;

            // Zeile ab pivotZeile suchen, die in Spalte x einen Eintrag hat
            var gefunden = -1;
            for (int y = pivotZeile; y < dimY; y++)
            {
                if (gleichungen[x, y] != 0)
                {
                    gefunden = y;
                    break;
                }
            }

            if (gefunden == -1) continue; // freie Spalte, pivotZeile bleibt gleich

            if (gefunden != pivotZeile)
            {
                for (int xx = 0; xx < dimX; xx++)
                {
                    (gleichungen[xx, pivotZeile], gleichungen[xx, gefunden]) =
                        (gleichungen[xx, gefunden], gleichungen[xx, pivotZeile]);
                }
            }

            // in allen anderen Zeilen (oben und unten) Spalte x eliminieren
            for (int y = 0; y < dimY; y++)
            {
                if (y == pivotZeile) continue;
                if (gleichungen[x, y] == 0) continue;

                var faktorFuerRefZeile = gleichungen[x, y];
                var faktorFuerZuEleminierendeZeile = gleichungen[x, pivotZeile];

                //Überlauf prüfen, könnte schnell zu gross werden, wegen ggt, vermeidet hier aber decimal
                checked
                {
                    for (int xx = 0; xx < dimX; xx++)
                    {
                        gleichungen[xx, y] = faktorFuerZuEleminierendeZeile * gleichungen[xx, y] -
                                             faktorFuerRefZeile * gleichungen[xx, pivotZeile];
                    }
                }

                KuerzeZeile(gleichungen, y, dimX);
            }

            pivotZeile++;
        }

        return gleichungen;
    }

    private static void KuerzeZeile(long[,] gleichungen, int y, int dimX)
    {
        long ggt = 0;
        for (int xx = 0; xx < dimX; xx++)
        {
            ggt = Ggt(ggt, Math.Abs(gleichungen[xx, y]));
        }

        if (ggt > 1)
        {
            for (int xx = 0; xx < dimX; xx++)
            {
                gleichungen[xx, y] /= ggt;
            }
        }
    }

    private static long Ggt(long a, long b)
    {
        while (b != 0)
        {
            var rest = a % b;
            a = b;
            b = rest;
        }

        return a;
    }

    public static int[,] SortMatrixGleichungen(int[,] gleichungen)
    {
        var dimX = gleichungen.GetLength(0);
        var dimY = gleichungen.GetLength(1);
        var yPointer = 0;
        var kopierteZeilen = new List<int>();
        var resultGleichungen = new int[dimX, dimY];
        for (int x = 0; x < dimX; x++)
        {
            if (x >= dimY || yPointer >= dimY) break;
            for (int y = 0; y < dimY; y++)
            {
                if (kopierteZeilen.Contains(y)) continue;
                if (gleichungen[x, y] != 0)
                {
                    kopierteZeilen.Add(y);
                    for (int xx = 0; xx < dimX; xx++)
                    {
                        resultGleichungen[xx, yPointer] = gleichungen[xx, y];
                        //gleichungen[xx, y] = 0;
                    }

                    yPointer++;
                }
            }
        }

        for (int y = 0; y < dimY; y++)
        {
            if (kopierteZeilen.Contains(y)) continue;
            for (int xx = 0; xx < dimX; xx++)
            {
                resultGleichungen[xx, yPointer] = gleichungen[xx, y];
                gleichungen[xx, y] = 0;
            }

            yPointer++;
        }

        return resultGleichungen;
    }

    public static int[,] GaussElimination(int[,] gleichungen)
    {
        var dimX = gleichungen.GetLength(0);
        var dimY = gleichungen.GetLength(1);
        //var resultGleichungen = new int[dimX, dimY];
        for (int x = 0; x < dimX; x++)
        {
            if (x >= dimY) break;
            for (int y = x; y < dimY - 1; y++)
            {
                if (gleichungen[x, y + 1] != 0)
                {
                    if (gleichungen[x, x] == 0) continue; //ReferenzZEILE ist gleich der SPALTE, daher x,x
                    /*var faktor = gleichungen[x, y + 1] / gleichungen[x, x];
                    if (faktor is < 1 and > 0)
                    {
                        var nenner = gleichungen[x, y + 1];
                        var zaehler = gleichungen[x, x];
                        Console.WriteLine($"1/x: {1 / faktor} Nenner: {nenner} Zaehler: {zaehler}");
                        var stopStr = "";
                    }*/
                    //cur-ref -> ref * cur - cur * ref
                    var faktorFuerRefZeile = gleichungen[x, y + 1];
                    var faktorFuerZuEleminierendeZeile = gleichungen[x, x];
                    for (int xx = 0; xx < dimX; xx++)
                    {
                        //resultGleichungen[xx, y] = gleichungen[xx, y];
                        try
                        {
                            //gleichungen[xx, y + 1] -= faktor * gleichungen[xx, x];
                            //gleichungen[xx, y + 1] = Math.Round(gleichungen[xx, y + 1], 5);
                            //gleichungen[xx, y + 1] *= 6;
                            gleichungen[xx, y + 1] = faktorFuerZuEleminierendeZeile * gleichungen[xx, y + 1] -
                                                     faktorFuerRefZeile * gleichungen[xx, x];
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e);
                            throw;
                        }
                        //gleichungen[xx, y] = 0;
                    }
                }
            }

            //Console.WriteLine($"Spalte: {x}");
            gleichungen = SortMatrixGleichungen(gleichungen);
            //PrintGleichungsMatrix(gleichungen);
            //break;
        }

        //PrintGleichungsMatrix(gleichungen);
        return gleichungen;
    }


    public static void PrintGleichungsMatrix(long[,] gleichungen)
    {
        for (int y = 0; y < gleichungen.GetLength(1); y++)
        {
            var newLineStr = "";
            for (int x = 0; x < gleichungen.GetLength(0); x++)
            {
                newLineStr += gleichungen[x, y].ToString().PadLeft(6, ' ');
            }

            Console.WriteLine(newLineStr);
        }
    }
}