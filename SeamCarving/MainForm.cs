using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using ZGraphTools;

namespace SeamCarving
{
    public partial class MainForm : Form
    {
        private RGBPixel[,] originalImage;
        private RGBPixel[,] currentImage;

        public MainForm()
        {
            InitializeComponent();
            // BONUS 3: connect mouse marking
            picProcessed.MouseDown += picProcessed_MouseDown;
            picProcessed.MouseUp += picProcessed_MouseUp;
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.bmp;*.jpg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                originalImage = ImageOperations.OpenImage(ofd.FileName);
                currentImage = (RGBPixel[,])originalImage.Clone();
                ImageOperations.DisplayImage(originalImage, picOriginal);
                ImageOperations.DisplayImage(currentImage, picProcessed);
                // BONUS 3: start with an empty mask of the current image size
                ClearMask();

                numTargetWidth.Maximum = ImageOperations.GetWidth(originalImage);
                numTargetHeight.Maximum = ImageOperations.GetHeight(originalImage);
                numTargetWidth.Value = ImageOperations.GetWidth(originalImage);
                numTargetHeight.Value = ImageOperations.GetHeight(originalImage);

                lblStatus.Text = string.Format("Loaded {0}x{1}", ImageOperations.GetWidth(originalImage), ImageOperations.GetHeight(originalImage));
            }
        }

        private void btnCarveDP_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Please load an image first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int targetW = (int)numTargetWidth.Value;
            int targetH = (int)numTargetHeight.Value;

            try
            {
                Stopwatch sw = Stopwatch.StartNew();
                int currentW = ImageOperations.GetWidth(currentImage);
                int currentH = ImageOperations.GetHeight(currentImage);

                int seamsToRemoveW = Math.Max(0, currentW - targetW);
                int seamsToRemoveH = Math.Max(0, currentH - targetH);

                for (int i = 0; i < seamsToRemoveW; i++)
                {
                    double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                    // BONUS 3: add the mask to the energy
                    ObjectMask.Apply(energy, mask);
                    int[] seam = SeamCarvingAlgorithms.FindVerticalSeam_DP(energy);
                    currentImage = SeamCarvingAlgorithms.RemoveVerticalSeam(currentImage, seam);
                    // BONUS 3: shrink the mask with the image
                    mask = ObjectMask.RemoveVerticalSeam(mask, seam);
                }

                for (int i = 0; i < seamsToRemoveH; i++)
                {
                    double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                    // BONUS 3: add the mask to the energy
                    ObjectMask.Apply(energy, mask);
                    int[] seam = SeamCarvingAlgorithms.FindHorizontalSeam_DP(energy);
                    currentImage = SeamCarvingAlgorithms.RemoveHorizontalSeam(currentImage, seam);
                    // BONUS 3: shrink the mask with the image
                    mask = ObjectMask.RemoveHorizontalSeam(mask, seam);
                }
                sw.Stop();

                ImageOperations.DisplayImage(currentImage, picProcessed);
                lblStatus.Text = string.Format("Resized (DP) to {0}x{1} in {2:F2} ms", targetW, targetH, sw.Elapsed.TotalMilliseconds);
            }
            catch (NotImplementedException ex)
            {
                MessageBox.Show(ex.Message, "Not Implemented Yet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCarveDAG_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Please load an image first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int targetW = (int)numTargetWidth.Value;

            try
            {
                Stopwatch sw = Stopwatch.StartNew();
                int currentW = ImageOperations.GetWidth(currentImage);
                int seamsToRemoveW = Math.Max(0, currentW - targetW);

                for (int i = 0; i < seamsToRemoveW; i++)
                {
                    double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                    // BONUS 3: add the mask to the energy
                    ObjectMask.Apply(energy, mask);
                    int[] seam = SeamCarvingAlgorithms.FindVerticalSeam_DAG(energy);
                    currentImage = SeamCarvingAlgorithms.RemoveVerticalSeam(currentImage, seam);
                    // BONUS 3: shrink the mask with the image
                    mask = ObjectMask.RemoveVerticalSeam(mask, seam);
                }
                sw.Stop();

                ImageOperations.DisplayImage(currentImage, picProcessed);
                lblStatus.Text = string.Format("Resized (DAG) to width {0} in {1:F2} ms", targetW, sw.Elapsed.TotalMilliseconds);
            }
            catch (NotImplementedException ex)
            {
                MessageBox.Show(ex.Message, "Not Implemented Yet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHighlightSeam_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Please load an image first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                // BONUS 3: add the mask to the energy
                ObjectMask.Apply(energy, mask);
                int[] seam = SeamCarvingAlgorithms.FindVerticalSeam_DP(energy);
                RGBPixel[,] highlighted = ImageOperations.HighlightSeam(currentImage, seam, true, Color.Red);
                ImageOperations.DisplayImage(highlighted, picProcessed);
                lblStatus.Text = "Minimum Energy Vertical Seam Highlighted in Red.";
            }
            catch (NotImplementedException ex)
            {
                MessageBox.Show(ex.Message, "Not Implemented Yet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;
            currentImage = (RGBPixel[,])originalImage.Clone();
            ImageOperations.DisplayImage(currentImage, picProcessed);
            // BONUS 3: start with an empty mask of the current image size
            ClearMask();
            numTargetWidth.Value = ImageOperations.GetWidth(originalImage);
            numTargetHeight.Value = ImageOperations.GetHeight(originalImage);
            lblStatus.Text = "Image reset to original.";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("No processed image to save.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "BMP Image|*.bmp";
            sfd.FileName = string.Format("Output_{0}x{1}.bmp", ImageOperations.GetWidth(currentImage), ImageOperations.GetHeight(currentImage));
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ImageOperations.SaveImage(currentImage, sfd.FileName);
                lblStatus.Text = "Saved output image to: " + sfd.FileName;
            }
        }

        private void btnZGraph_Click(object sender, EventArgs e)
        {
            if (originalImage == null)
            {
                MessageBox.Show("Please load an image first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            double[] seamCounts = { 5, 10, 15, 20, 25, 30 };
            int maxK = (int)seamCounts[seamCounts.Length - 1];

            if (ImageOperations.GetWidth(originalImage) <= maxK)
            {
                MessageBox.Show(string.Format("The image must be wider than {0} pixels.", maxK), "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            double[] dpTimes = new double[seamCounts.Length];
            double[] dagTimes = new double[seamCounts.Length];

            try
            {
                Cursor = Cursors.WaitCursor;
                lblStatus.Text = "Benchmarking DP vs DAG...";
                lblStatus.Refresh();

                // Warm-up so JIT compilation is not counted in the first measurement
                TimeVerticalCarving(1, SeamCarvingAlgorithms.FindVerticalSeam_DP);
                TimeVerticalCarving(1, SeamCarvingAlgorithms.FindVerticalSeam_DAG);

                for (int i = 0; i < seamCounts.Length; i++)
                {
                    int k = (int)seamCounts[i];
                    dpTimes[i] = TimeVerticalCarving(k, SeamCarvingAlgorithms.FindVerticalSeam_DP);
                    dagTimes[i] = TimeVerticalCarving(k, SeamCarvingAlgorithms.FindVerticalSeam_DAG);
                }

                ZGraphForm zf = new ZGraphForm("Seam Carving Execution Time: DP vs DAG", "Number of Removed Seams (K)", "Execution Time (ms)");
                zf.add_points("Dynamic Programming", seamCounts, dpTimes, Color.Blue, ZedGraph.SymbolType.Circle);
                zf.add_points("DAG Shortest Path", seamCounts, dagTimes, Color.Red, ZedGraph.SymbolType.Square);
                zf.Show();
                lblStatus.Text = "Benchmark complete.";
            }
            catch (NotImplementedException ex)
            {
                lblStatus.Text = "Benchmark stopped.";
                MessageBox.Show(ex.Message, "Not Implemented Yet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Benchmark stopped.";
                MessageBox.Show("Error: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // Removes k vertical seams from the loaded image and returns the elapsed time in milliseconds
        private double TimeVerticalCarving(int k, Func<double[,], int[]> findSeam)
        {
            RGBPixel[,] image = originalImage;      // never modified: each removal returns a new array
            Stopwatch sw = Stopwatch.StartNew();

            for (int i = 0; i < k; i++)
            {
                double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(image);
                int[] seam = findSeam(energy);
                image = SeamCarvingAlgorithms.RemoveVerticalSeam(image, seam);
            }

            sw.Stop();
            return sw.Elapsed.TotalMilliseconds;
        }

        private void btnCarveOptimal_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("No processed image to save.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int kw = Math.Max(0, ImageOperations.GetWidth(currentImage) - (int)numTargetWidth.Value);
            int kh = Math.Max(0, ImageOperations.GetHeight(currentImage) - (int)numTargetHeight.Value);

            try
            {
                System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
                double cost;
                string order;
                currentImage = SeamOrdering.Resize(currentImage, kw, kh, out cost, out order);
                sw.Stop();

                ImageOperations.DisplayImage(currentImage, picProcessed);
                // BONUS 3: start with an empty mask of the current image size
                ClearMask();
                lblStatus.Text = string.Format("Optimal: cost {0:F2}, {1:F0} ms", cost, sw.Elapsed.TotalMilliseconds);
                MessageBox.Show(order, "Removal Order");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCarveForward_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Please load an image first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int targetW = (int)numTargetWidth.Value;

            try
            {
                Stopwatch sw = Stopwatch.StartNew();
                int currentW = ImageOperations.GetWidth(currentImage);
                int seamsToRemoveW = Math.Max(0, currentW - targetW);

                for (int i = 0; i < seamsToRemoveW; i++)
                {
                    int[] seam = ForwardEnergyDP.FindVerticalSeam_Forward(currentImage);
                    currentImage = SeamCarvingAlgorithms.RemoveVerticalSeam(currentImage, seam);
                }
                sw.Stop();

                ImageOperations.DisplayImage(currentImage, picProcessed);
                // BONUS 3: start with an empty mask of the current image size
                ClearMask();
                lblStatus.Text = string.Format("Resized (Forward Energy DP) to width {0} in {1:F2} ms", targetW, sw.Elapsed.TotalMilliseconds);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===== BONUS 3 START: mouse marking and preview (left = protect, right = erase) =====
        private int[,] mask;      // always the same size as currentImage
        private Point dragStart;

        private void ClearMask()
        {
            mask = new int[ImageOperations.GetHeight(currentImage), ImageOperations.GetWidth(currentImage)];
        }

        // Mouse position in the PictureBox (Zoom mode) -> pixel position in the image
        private Point ToImage(Point p)
        {
            double w = mask.GetLength(1), h = mask.GetLength(0);
            Size box = picProcessed.ClientSize;
            double s = Math.Min(box.Width / w, box.Height / h);
            return new Point((int)Math.Floor((p.X - (box.Width - w * s) / 2) / s),
                             (int)Math.Floor((p.Y - (box.Height - h * s) / 2) / s));
        }

        private void picProcessed_MouseDown(object sender, MouseEventArgs e)
        {
            dragStart = e.Location;
        }

        private void picProcessed_MouseUp(object sender, MouseEventArgs e)
        {
            if (mask == null) return;
            if (e.Button != MouseButtons.Left && e.Button != MouseButtons.Right) return;

            Point a = ToImage(dragStart), b = ToImage(e.Location);
            int value = e.Button == MouseButtons.Left ? 1 : -1;
            int H = mask.GetLength(0), W = mask.GetLength(1);

            for (int y = Math.Max(0, Math.Min(a.Y, b.Y)); y <= Math.Min(H - 1, Math.Max(a.Y, b.Y)); y++)
                for (int x = Math.Max(0, Math.Min(a.X, b.X)); x <= Math.Min(W - 1, Math.Max(a.X, b.X)); x++)
                    mask[y, x] = value;

            ShowMask();
        }

        // Preview only: green = protect, red = erase. currentImage is not changed.
        private void ShowMask()
        {
            RGBPixel[,] view = (RGBPixel[,])currentImage.Clone();
            for (int y = 0; y < mask.GetLength(0); y++)
                for (int x = 0; x < mask.GetLength(1); x++)
                {
                    if (mask[y, x] > 0) view[y, x].green = (byte)((view[y, x].green + 255) / 2);
                    if (mask[y, x] < 0) view[y, x].red = (byte)((view[y, x].red + 255) / 2);
                }
            ImageOperations.DisplayImage(view, picProcessed);
        }
        // ===== BONUS 3 END =====
    }
}
