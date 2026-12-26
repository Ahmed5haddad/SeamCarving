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
                    int[] seam = SeamCarvingAlgorithms.FindVerticalSeam_DP(energy);
                    currentImage = SeamCarvingAlgorithms.RemoveVerticalSeam(currentImage, seam);
                }

                for (int i = 0; i < seamsToRemoveH; i++)
                {
                    double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                    int[] seam = SeamCarvingAlgorithms.FindHorizontalSeam_DP(energy);
                    currentImage = SeamCarvingAlgorithms.RemoveHorizontalSeam(currentImage, seam);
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
                    int[] seam = SeamCarvingAlgorithms.FindVerticalSeam_DAG(energy);
                    currentImage = SeamCarvingAlgorithms.RemoveVerticalSeam(currentImage, seam);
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
                lblStatus.Text = string.Format("Resized (Forward Energy DP) to width {0} in {1:F2} ms", targetW, sw.Elapsed.TotalMilliseconds);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
