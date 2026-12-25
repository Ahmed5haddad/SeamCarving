using System;

namespace SeamCarving
{
    // Do not change the class name or any function signature.
    // You can add helper functions inside this class if needed.
    public class SeamCarvingAlgorithms
    {
        // 1. Calculate Dual-Gradient energy for each pixel in imageMatrix [Height, Width]
        public static double[,] CalculateEnergy(RGBPixel[,] imageMatrix)
        {

            int height = imageMatrix.GetLength(0);
            int width = imageMatrix.GetLength(1);
            double[,] energy = new double[height, width];

            for (int y = 0; y < height; y++)
            {

                int yUp = (y == 0) ? height - 1 : y - 1;
                int yDown = (y == height - 1) ? 0 : y + 1;

                for (int x = 0; x < width; x++)
                {

                    int xLeft = (x == 0) ? width - 1 : x - 1;
                    int xRight = (x == width - 1) ? 0 : x + 1;

                    RGBPixel left = imageMatrix[y, xLeft];
                    RGBPixel right = imageMatrix[y, xRight];
                    RGBPixel up = imageMatrix[yUp, x];
                    RGBPixel down = imageMatrix[yDown, x];

                    int rx = right.red - left.red;
                    int gx = right.green - left.green;
                    int bx = right.blue - left.blue;

                    int ry = down.red - up.red;
                    int gy = down.green - up.green;
                    int by = down.blue - up.blue;

                    int dx2 = rx * rx + gx * gx + bx * bx;
                    int dy2 = ry * ry + gy * gy + by * by;

                    energy[y, x] = Math.Sqrt(dx2 + dy2);
                }
            }

            return energy;
        }

        // 2. Find minimum vertical seam using Dynamic Programming (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DP(double[,] energyMatrix)
        {
            int height = energyMatrix.GetLength(0);         //O(1)
            int width = energyMatrix.GetLength(1);          //O(1)
            double[,] M = new double[height, width];        //O(H * W)
            int[,] parents = new int[height, width];        //O(H * W)
            int[] seam = new int[height];                   //O(H)
            int minX = 0;                                   //O(1)

            for (int x = 0; x < width; x++)                         //O(W)
                M[0, x] = energyMatrix[0, x];               //O(1)

            for (int y = 1; y < height; y++)                        //O(H)
            {
                for (int x = 0; x < width; x++)                     //O(W), Everything in body is O(1)
                {
                    double top = M[y - 1, x];
                    double topleft = x > 0 ? M[y - 1, x - 1] : double.MaxValue;
                    double topright = x < width - 1 ? M[y - 1, x + 1] : double.MaxValue;
                    int minPath = x;

                    if (topleft <= top)
                        minPath = x - 1;
                    if (topright < M[y - 1, minPath])
                        minPath = x + 1;

                    M[y, x] = energyMatrix[y, x] + M[y - 1, minPath];
                    parents[y, x] = minPath;

                }
            }                                                       //Total: O(H * W)

            for (int x = 1; x < width; x++)                         // O(W) //pick start
                if (M[height - 1, x] < M[height - 1, minX]) //O(1)
                    minX = x;                               //O(1)
            seam[height - 1] = minX;                        //O(1)

            for (int y = height - 2; y >= 0; y--)                   // O(H) //backtrack
                seam[y] = parents[y + 1, seam[y + 1]];      //O(1)

            return seam;
        }                                                           //Total: O(H * W)

        // 3. Find minimum vertical seam using DAG Shortest Path (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DAG(double[,] energyMatrix)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 4. Find minimum horizontal seam using Dynamic Programming (returns row index per column, length = Width)
        public static int[] FindHorizontalSeam_DP(double[,] energyMatrix)
        {
            int height = energyMatrix.GetLength(0);         //O(1)
            int width = energyMatrix.GetLength(1);          //O(1)
            double[,] M = new double[height, width];        //O(H * W)
            int[,] parents = new int[height, width];        //O(H * W)
            int[] seam = new int[width];                    //O(W)
            int minY = 0;                                   //O(1)

            for (int y = 0; y < height; y++)                        //O(H)
                M[y, 0] = energyMatrix[y, 0];               //O(1)

            for (int x = 1; x < width; x++)                         //O(W)
            {
                for (int y = 0; y < height; y++)                    //O(H), Everything in body is O(1)
                {
                    double left = M[y, x - 1];
                    double upleft = y > 0 ? M[y - 1, x - 1] : double.MaxValue;
                    double downleft = y < height - 1 ? M[y + 1, x - 1] : double.MaxValue;
                    int minPath = y;

                    if (upleft <= left)
                        minPath = y - 1;
                    if (downleft < M[minPath, x - 1])
                        minPath = y + 1;

                    M[y, x] = energyMatrix[y, x] + M[minPath, x - 1];
                    parents[y, x] = minPath;
                }
            }                                                       //Total: O(H * W)

            for (int y = 1; y < height; y++)                        // O(H) //pick start
                if (M[y, width - 1] < M[minY, width - 1])   //O(1)
                    minY = y;                               //O(1)
            seam[width - 1] = minY;                         //O(1)

            for (int x = width - 2; x >= 0; x--)                    // O(W) //backtrack
                seam[x] = parents[seam[x + 1], x + 1];      //O(1)

            return seam;
        }                                                           //Total: O(H * W)

        // 5. Remove vertical seam and return new image of size [Height, Width - 1]
        public static RGBPixel[,] RemoveVerticalSeam(RGBPixel[,] imageMatrix, int[] seam)
        {
            int height = imageMatrix.GetLength(0);                  // O(1)
            int width = imageMatrix.GetLength(1);                   // O(1)
            RGBPixel[,] result = new RGBPixel[height, width - 1];   // O(H * W)

            for (int x = 0; x < height; x++)                        // O(H)
            {
                int removed = seam[x];                              // O(1) per run, O(H) total

                for (int y = 0; y < removed; y++)                   // O(W) per row, O(H * W) total
                    result[x, y] = imageMatrix[x, y];               // O(1) per run, O(H * W) total

                for (int y = removed; y < width - 1; y++)           // O(W) per row, O(H * W) total
                    result[x, y] = imageMatrix[x, y + 1];           // O(1) per run, O(H * W) total
            }

            return result;                                          // O(1)
                                                                    // Total Time = O(H * W), Space = O(H * W)
            // throw new NotImplementedException();
        }

        // 6. Remove horizontal seam and return new image of size [Height - 1, Width]
        public static RGBPixel[,] RemoveHorizontalSeam(RGBPixel[,] imageMatrix, int[] seam)
        {
            int height = imageMatrix.GetLength(0);                  // O(1)
            int width = imageMatrix.GetLength(1);                   // O(1)
            RGBPixel[,] result = new RGBPixel[height - 1, width];   // O(H * W)

            for (int y = 0; y < width; y++)                         // O(W)
            {
                int removed = seam[y];                              // O(1) per run, O(W) total

                for (int x = 0; x < removed; x++)                   // O(H) per column, O(W * H) total
                    result[x, y] = imageMatrix[x, y];               // O(1) per run, O(W * H) total

                for (int x = removed; x < height - 1; x++)          // O(H) per column, O(W * H) total
                    result[x, y] = imageMatrix[x + 1, y];           // O(1) per run, O(W * H) total
            }

            return result;                                          // O(1)
                                                                    // Total Time = O(W * H), Space = O(W * H)
            //throw new NotImplementedException();
        }
    }
}
