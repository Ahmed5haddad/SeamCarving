namespace SeamCarving
{
    // BONUS 3 (new file): 1 = protect, -1 = erase, 0 = normal
    public static class ObjectMask
    {
        private const double Weight = 1000000.0;

        public static void Apply(double[,] energy, int[,] mask)
        {
            for (int y = 0; y < energy.GetLength(0); y++)
                for (int x = 0; x < energy.GetLength(1); x++)
                    energy[y, x] += mask[y, x] * Weight;
        }

        public static int[,] RemoveVerticalSeam(int[,] mask, int[] seam)
        {
            int H = mask.GetLength(0), W = mask.GetLength(1);
            int[,] result = new int[H, W - 1];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W - 1; x++)
                    result[y, x] = mask[y, x < seam[y] ? x : x + 1];
            return result;
        }

        public static int[,] RemoveHorizontalSeam(int[,] mask, int[] seam)
        {
            int H = mask.GetLength(0), W = mask.GetLength(1);
            int[,] result = new int[H - 1, W];
            for (int x = 0; x < W; x++)
                for (int y = 0; y < H - 1; y++)
                    result[y, x] = mask[y < seam[x] ? y : y + 1, x];
            return result;
        }
    }
}
