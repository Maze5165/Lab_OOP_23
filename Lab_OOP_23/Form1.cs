using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab_OOP_23
{
    public partial class Form1 : Form
    {
        double r_val = 1;
        double h_val = 1;
        bool drawCurve = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtR.Text, out r_val) || !double.TryParse(txtH.Text, out h_val))
            {
                MessageBox.Show("Помилка вводу! Введіть числа.");
                return;
            }
            drawCurve = true;
            pictureBox1.Invalidate();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            int w = pictureBox1.Width;
            int h_px = pictureBox1.Height;
            int cx = w / 2;
            int cy = h_px / 2;

            Pen axisPen = new Pen(Color.Black, 1);
            g.DrawLine(axisPen, 0, cy, w, cy);
            g.DrawLine(axisPen, cx, 0, cx, h_px);

            Font font = new Font("Arial", 8);
            Brush brush = Brushes.Black;
            g.DrawString("X", font, brush, w - 15, cy + 5);
            g.DrawString("Y", font, brush, cx + 5, 5);

            int scale = 30;

            for (int i = 0; i < w; i += scale)
            {
                g.DrawLine(axisPen, i, cy - 3, i, cy + 3);
            }
            for (int i = 0; i < h_px; i += scale)
            {
                g.DrawLine(axisPen, cx - 3, i, cx + 3, i);
            }

            if (!drawCurve) return;

            Pen curvePen = new Pen(Color.Red, 2);
            PointF? prevPoint = null;

            for (double t = -20; t <= 20; t += 0.1)
            {
                double x = r_val * t - h_val * Math.Sin(t);
                double y = r_val - h_val * Math.Cos(t);

                float screenX = (float)(cx + x * scale);
                float screenY = (float)(cy - y * scale);

                PointF currentPoint = new PointF(screenX, screenY);

                if (prevPoint != null)
                {
                    g.DrawLine(curvePen, prevPoint.Value, currentPoint);
                }
                prevPoint = currentPoint;
            }
        }
    }
}