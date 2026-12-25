using System;

namespace SeamCarving
{
    
    public static class SeamOrdering
    {
        public static RGBPixel[,] Resize(RGBPixel[,] image, int kw, int kh,
                                         out double totalCost, out string order)
        {
            double[,] cost = new double[kh + 1, kw + 1];   
            char[,] choice = new char[kh + 1, kw + 1];     
            RGBPixel[][,] row = new RGBPixel[kw + 1][,];   

            for (int r = 0; r <= kh; r++)
            {
                for (int c = 0; c <= kw; c++)
                {
                    if (r == 0 && c == 0)
                    {
                        row[0] = image;
                        continue;
                    }

                    double fromTop = double.PositiveInfinity;
                    double fromLeft = double.PositiveInfinity;
                    int[] hSeam = null, vSeam = null;

                  
                    if (r > 0)
                    {
                        double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(row[c]);
                        hSeam = SeamCarvingAlgorithms.FindHorizontalSeam_DP(energy);
                        double sum = 0;
                        for (int x = 0; x < hSeam.Length; x++) sum += energy[hSeam[x], x];
                        fromTop = cost[r - 1, c] + sum;
                    }

                  
                    if (c > 0)
                    {
                        double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(row[c - 1]);
                        vSeam = SeamCarvingAlgorithms.FindVerticalSeam_DP(energy);
                        double sum = 0;
                        for (int y = 0; y < vSeam.Length; y++) sum += energy[y, vSeam[y]];
                        fromLeft = cost[r, c - 1] + sum;
                    }

                    if (fromLeft <= fromTop)
                    {
                        cost[r, c] = fromLeft;
                        choice[r, c] = 'V';
                        row[c] = SeamCarvingAlgorithms.RemoveVerticalSeam(row[c - 1], vSeam);
                    }
                    else
                    {
                        cost[r, c] = fromTop;
                        choice[r, c] = 'H';
                        row[c] = SeamCarvingAlgorithms.RemoveHorizontalSeam(row[c], hSeam);
                    }
                }
            }

           
            char[] path = new char[kh + kw];
            int i = kh, j = kw;
            for (int k = path.Length - 1; k >= 0; k--)
            {
                path[k] = choice[i, j];
                if (path[k] == 'V') j--;
                else i--;
            }

            totalCost = cost[kh, kw];
            order = new string(path);
            return row[kw];
        }
    }
}
