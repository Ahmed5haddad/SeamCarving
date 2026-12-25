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
            // Write your code here
            throw new NotImplementedException();
        }

        // 2. Find minimum vertical seam using Dynamic Programming (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DP(double[,] energyMatrix)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 3. Find minimum vertical seam using DAG Shortest Path (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DAG(double[,] energyMatrix)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 4. Find minimum horizontal seam using Dynamic Programming (returns row index per column, length = Width)
        public static int[] FindHorizontalSeam_DP(double[,] energyMatrix)
        {
            // Write your code here
            throw new NotImplementedException();
        }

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

            // Write your code here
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


            // Write your code here
            //throw new NotImplementedException();
        }
    }
}
