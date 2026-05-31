using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab9OOP
{
    public partial class Form1 : Form
    {
        Bitmap bmp;
        Graphics g;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double R = Convert.ToDouble(textBoxR.Text);
            double r = Convert.ToDouble(textBoxL.Text);

            double m = r / R;

            int w = pictureBox1.Width;
            int h = pictureBox1.Height;

            bmp = new Bitmap(w, h);
            g = Graphics.FromImage(bmp);

            g.Clear(Color.White);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Pen axisPen = new Pen(Color.Black, 2);
            Pen graphPen = new Pen(Color.Blue, 2);

            int cx = w / 2;
            int cy = h / 2;

            double scale = 50;

            g.DrawLine(axisPen, 0, cy, w, cy);
            g.DrawLine(axisPen, cx, 0, cx, h);

            Font font = new Font("Arial", 10);
            Brush br = Brushes.Black;

            g.DrawString("0", font, br, cx + 3, cy + 3);

            g.DrawString("1", font, br, cx + 50 + 3, cy + 3);
            g.DrawString("-1", font, br, cx - 50 + 3, cy + 3);

            g.DrawString("1", font, br, cx + 3, cy - 50 + 3);
            g.DrawString("-1", font, br, cx + 3, cy + 50 + 3);

            g.DrawString("X", font, br, w - 20, cy - 20);
            g.DrawString("Y", font, br, cx + 5, 5);

            PointF? prev = null;

            for (double t = 0; t <= 20 * Math.PI; t += 0.01)
            {
                double x = (R + m * R) * Math.Cos(m * t) - m * Math.Cos((1 + m) * t);
                double y = (R + m * R) * Math.Sin(m * t) - m * Math.Sin((1 + m) * t);

                float px = cx + (float)(x * scale);
                float py = cy - (float)(y * scale);

                if (prev != null)
                    g.DrawLine(graphPen, prev.Value, new PointF(px, py));

                prev = new PointF(px, py);
            }

            pictureBox1.Image = bmp;
        }
    }
}