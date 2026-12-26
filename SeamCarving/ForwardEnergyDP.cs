using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeamCarving
{
    public static class ForwardEnergyDP
    {
        private static int Diff(RGBPixel a, RGBPixel b)
        {
            return Math.Abs(a.red - b.red)
                 + Math.Abs(a.green - b.green)
                 + Math.Abs(a.blue - b.blue);
        }

        public static int[] FindVerticalSeam_Forward(RGBPixel[,] imageMatrix)
        {
            int height = imageMatrix.GetLength(0);
            int width = imageMatrix.GetLength(1);

            double[,] M = new double[height, width];
            int[,] parent = new int[height, width];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int xLeft = (x == 0) ? width - 1 : x - 1;
                    int xRight = (x == width - 1) ? 0 : x + 1;

                    RGBPixel left = imageMatrix[y, xLeft];
                    RGBPixel right = imageMatrix[y, xRight];


                    int cU = Diff(right, left);

                    if (y == 0)
                    {
                        M[y, x] = cU;
                        continue;
                    }

                    RGBPixel up = imageMatrix[y - 1, x];
                    int cL = cU + Diff(up, left);
                    int cR = cU + Diff(up, right);

                    double best = double.PositiveInfinity;
                    int bestX = x;


                    if (x > 0 && M[y - 1, x - 1] + cL < best)
                    {
                        best = M[y - 1, x - 1] + cL;
                        bestX = x - 1;
                    }
                    if (M[y - 1, x] + cU < best)
                    {
                        best = M[y - 1, x] + cU;
                        bestX = x;
                    }
                    if (x < width - 1 && M[y - 1, x + 1] + cR < best)
                    {
                        best = M[y - 1, x + 1] + cR;
                        bestX = x + 1;
                    }

                    M[y, x] = best;
                    parent[y, x] = bestX;
                }
            }

            int minX = 0;
            for (int x = 1; x < width; x++)
                if (M[height - 1, x] < M[height - 1, minX])
                    minX = x;


            int[] seam = new int[height];
            seam[height - 1] = minX;
            for (int y = height - 1; y > 0; y--)
                seam[y - 1] = parent[y, seam[y]];

            return seam;
        }
    }
}
