using System;
using System.Drawing;
using System.Windows.Forms;

namespace SeamCarving
{
    // Protection / removal mask: painting with the mouse and keeping the mask aligned with the image
    public partial class MainForm
    {
        private const sbyte Protect = 1, Remove = -1, None = 0;
        private const double MaskWeight = 1e7;      // far larger than any normal energy difference

        private sbyte[,] mask;                      // same size as currentImage
        private ComboBox cmbBrush;
        private NumericUpDown numBrush;
        private Point lastPoint;
        private bool painting;

        private void InitMaskControls()
        {
            ClientSize = new Size(ClientSize.Width, ClientSize.Height + 40);
            int top = ClientSize.Height - 38;

            cmbBrush = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(12, top), Width = 150 };
            cmbBrush.Items.AddRange(new object[] { "Mask: Off", "Protect (green)", "Remove (red)", "Eraser" });
            cmbBrush.SelectedIndex = 0;
            Label lbl = new Label { Text = "Brush size:", AutoSize = true, Location = new Point(175, top + 4) };
            numBrush = new NumericUpDown { Minimum = 2, Maximum = 100, Value = 15, Location = new Point(245, top), Width = 55 };
            Button btnClear = new Button { Text = "Clear Mask", Location = new Point(315, top - 3), Size = new Size(100, 28) };
            Button btnErase = new Button { Text = "Erase Object", Location = new Point(423, top - 3), Size = new Size(110, 28) };

            btnClear.Click += (s, e) => { if (currentImage != null) { ResetMask(); RefreshView(); } };
            btnErase.Click += btnEraseObject_Click;
            picProcessed.MouseDown += picProcessed_MouseDown;
            picProcessed.MouseMove += picProcessed_MouseMove;
            picProcessed.MouseUp += (s, e) => painting = false;

            Controls.AddRange(new Control[] { cmbBrush, lbl, numBrush, btnClear, btnErase });
        }

        private void ResetMask()
        {
            mask = new sbyte[ImageOperations.GetHeight(currentImage), ImageOperations.GetWidth(currentImage)];
        }

        private bool HasMask()
        {
            foreach (sbyte m in mask)
                if (m != None) return true;
            return false;
        }

        // Extra energy per pixel: large positive to protect, large negative to remove
        private double[,] MaskBias()
        {
            int height = mask.GetLength(0), width = mask.GetLength(1);
            double[,] bias = new double[height, width];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    bias[y, x] = mask[y, x] * MaskWeight;
            return bias;
        }

        private double[,] MaskedEnergy()
        {
            double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
            for (int y = 0; y < mask.GetLength(0); y++)
                for (int x = 0; x < mask.GetLength(1); x++)
                    energy[y, x] += mask[y, x] * MaskWeight;
            return energy;
        }

        // Removes a seam from both the image and the mask so they stay aligned
        private void RemoveSeam(int[] seam, bool vertical)
        {
            currentImage = vertical
                ? SeamCarvingAlgorithms.RemoveVerticalSeam(currentImage, seam)
                : SeamCarvingAlgorithms.RemoveHorizontalSeam(currentImage, seam);

            int height = ImageOperations.GetHeight(currentImage), width = ImageOperations.GetWidth(currentImage);
            sbyte[,] result = new sbyte[height, width];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    result[y, x] = vertical
                        ? mask[y, x < seam[y] ? x : x + 1]
                        : mask[y < seam[x] ? y : y + 1, x];
            mask = result;
        }

        // Shows the current image with the mask tinted on top (the saved image is not tinted)
        private void RefreshView()
        {
            ImageOperations.DisplayImage(currentImage, picProcessed);
            Bitmap bmp = (Bitmap)picProcessed.Image;
            for (int y = 0; y < mask.GetLength(0); y++)
                for (int x = 0; x < mask.GetLength(1); x++)
                    if (mask[y, x] != None) TintPixel(bmp, x, y);
            picProcessed.Invalidate();
        }

        private void TintPixel(Bitmap bmp, int x, int y)
        {
            RGBPixel p = currentImage[y, x];
            Color c = Color.FromArgb(p.red, p.green, p.blue);
            if (mask[y, x] != None)
            {
                Color tint = mask[y, x] == Protect ? Color.Lime : Color.Red;
                c = Color.FromArgb((c.R + tint.R) / 2, (c.G + tint.G) / 2, (c.B + tint.B) / 2);
            }
            bmp.SetPixel(x, y, c);
        }

        // Converts a mouse position on the zoomed PictureBox to image coordinates
        private Point ToImagePoint(Point mouse, out double scale)
        {
            Size box = picProcessed.ClientSize;
            int width = ImageOperations.GetWidth(currentImage), height = ImageOperations.GetHeight(currentImage);
            scale = Math.Min((double)box.Width / width, (double)box.Height / height);
            double offsetX = (box.Width - width * scale) / 2;
            double offsetY = (box.Height - height * scale) / 2;
            return new Point((int)Math.Floor((mouse.X - offsetX) / scale), (int)Math.Floor((mouse.Y - offsetY) / scale));
        }

        private void picProcessed_MouseDown(object sender, MouseEventArgs e)
        {
            if (currentImage == null || cmbBrush.SelectedIndex == 0 || e.Button != MouseButtons.Left) return;

            RefreshView();                          // also removes a highlighted seam, if one is shown
            double scale;
            lastPoint = ToImagePoint(e.Location, out scale);
            painting = true;
            picProcessed_MouseMove(sender, e);
        }

        private void picProcessed_MouseMove(object sender, MouseEventArgs e)
        {
            if (!painting) return;

            double scale;
            Point p = ToImagePoint(e.Location, out scale);
            int radius = Math.Max(1, (int)((int)numBrush.Value / (2 * scale)));
            sbyte value = cmbBrush.SelectedIndex == 1 ? Protect : cmbBrush.SelectedIndex == 2 ? Remove : None;

            // Stamp circles along the line from the last position so fast strokes have no gaps
            int dx = p.X - lastPoint.X, dy = p.Y - lastPoint.Y;
            int steps = Math.Max(1, Math.Max(Math.Abs(dx), Math.Abs(dy)) / Math.Max(1, radius / 2));
            for (int i = 0; i <= steps; i++)
                Stamp(lastPoint.X + dx * i / steps, lastPoint.Y + dy * i / steps, radius, value);

            lastPoint = p;
            picProcessed.Invalidate();
        }

        private void Stamp(int cx, int cy, int radius, sbyte value)
        {
            Bitmap bmp = (Bitmap)picProcessed.Image;
            for (int y = Math.Max(0, cy - radius); y <= Math.Min(mask.GetLength(0) - 1, cy + radius); y++)
                for (int x = Math.Max(0, cx - radius); x <= Math.Min(mask.GetLength(1) - 1, cx + radius); x++)
                    if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= radius * radius && mask[y, x] != value)
                    {
                        mask[y, x] = value;
                        TintPixel(bmp, x, y);
                    }
        }

        // Removes seams until no red pixels are left. Returns the number of seams removed.
        private int EraseMarked()
        {
            int minX = int.MaxValue, maxX = -1, minY = int.MaxValue, maxY = -1;
            for (int y = 0; y < mask.GetLength(0); y++)
                for (int x = 0; x < mask.GetLength(1); x++)
                    if (mask[y, x] == Remove)
                    {
                        minX = Math.Min(minX, x); maxX = Math.Max(maxX, x);
                        minY = Math.Min(minY, y); maxY = Math.Max(maxY, y);
                    }
            if (maxX < 0) return 0;

            // Cut across the object's shorter side so fewer seams are needed
            bool vertical = maxX - minX <= maxY - minY;
            int count = 0;

            while ((vertical ? mask.GetLength(1) : mask.GetLength(0)) > 1)
            {
                double[,] energy = MaskedEnergy();
                int[] seam = vertical
                    ? SeamCarvingAlgorithms.FindVerticalSeam_DP(energy)
                    : SeamCarvingAlgorithms.FindHorizontalSeam_DP(energy);

                bool hitsObject = false;
                for (int i = 0; i < seam.Length; i++)
                    if ((vertical ? mask[i, seam[i]] : mask[seam[i], i]) == Remove) hitsObject = true;
                if (!hitsObject) break;             // nothing left, or protection blocks the rest

                RemoveSeam(seam, vertical);
                count++;
            }
            return count;
        }

        private void btnEraseObject_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Please load an image first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Cursor = Cursors.WaitCursor;
            try
            {
                int count = EraseMarked();
                RefreshView();
                numTargetWidth.Value = ImageOperations.GetWidth(currentImage);
                numTargetHeight.Value = ImageOperations.GetHeight(currentImage);
                lblStatus.Text = count == 0
                    ? "Nothing to erase. Paint a red region first."
                    : string.Format("Erased object with {0} seams.", count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
    }
}
