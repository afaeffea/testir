using System;
using System.Drawing;
using System.Reflection.Emit;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CircleAreaApp
{
    public partial class Form1 : System.Windows.Forms.Form
    {
        private float dpiX, dpiY;
        private float radius = 0;
        private float scale = 1.0f;
        private PointF translation = new PointF(0, 0); 
        private bool isDragging = false;
        private Point lastMousePos;

        public Form1()
        {
            InitializeComponent();
            this.Text = "Построитель окружностей";
            this.Resize += Form1_Resize;

            pictureBox1.MouseWheel += PictureBox1_MouseWheel;
            pictureBox1.MouseDown += PictureBox1_MouseDown;
            pictureBox1.MouseMove += PictureBox1_MouseMove;
            pictureBox1.MouseUp += PictureBox1_MouseUp;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Text = "Длина радиуса окружности (1–20), см:";
            label2.Text = "Площадь заштрихованной области, см²:";
            button1.Text = "Рассчитать";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!float.TryParse(textBox1.Text, out radius))
            {
                MessageBox.Show("Некорректный ввод данных. Введите число от 1 до 20.");
                return;
            }

            if (radius < 1 || radius > 20)
            {
                MessageBox.Show("Радиус должен быть в диапазоне от 1 до 20 см.");
                return;
            }

            scale = 1.0f;
            translation = new PointF(0, 0);

            pictureBox1.Invalidate();
            float area = CalculateShadedArea(radius);
            label3.Text = area.ToString("0.00");
        }

        private float CalculateShadedArea(float r)
        {
            // Площадь равностороннего треугольника, образованного центрами окружностей
            double triangleArea = Math.Sqrt(3) / 4 * Math.Pow(2 * r, 2);
            // Площадь трёх круговых секторов (по 60° каждый)
            double sectorArea = 3 * (Math.PI * r * r / 6);
            // Заштрихованная область = треугольник - сектора
            double shadedArea = triangleArea - sectorArea;
            return (float)shadedArea;
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            dpiX = g.DpiX / 2.54f;
            dpiY = g.DpiY / 2.54f;

            float value = radius;
            if (value <= 0) return;

            float cx = pictureBox1.Width / 2 + translation.X;
            float cy = pictureBox1.Height / 2 + translation.Y;

            g.ScaleTransform(scale, scale);
            g.TranslateTransform(translation.X / scale, translation.Y / scale);

            Pen pen = new Pen(Color.Black, 2);
            Brush brush = new SolidBrush(Color.FromArgb(150, Color.Violet));

            // Координаты трёх окружностей (в вершинах треугольника)
            float offsetX = dpiX * value;
            float offsetY = dpiY * value * (float)Math.Sqrt(3) / 2;

            // Центры окружностей
            PointF c1 = new PointF(cx - offsetX / 2, cy + offsetY / 2);
            PointF c2 = new PointF(cx + offsetX / 2, cy + offsetY / 2);
            PointF c3 = new PointF(cx, cy - offsetY / 2);

            // Рисуем окружности
            g.DrawEllipse(pen, c1.X - dpiX * value / 2, c1.Y - dpiY * value / 2, dpiX * value, dpiY * value);
            g.DrawEllipse(pen, c2.X - dpiX * value / 2, c2.Y - dpiY * value / 2, dpiX * value, dpiY * value);
            g.DrawEllipse(pen, c3.X - dpiX * value / 2, c3.Y - dpiY * value / 2, dpiX * value, dpiY * value);

            // Заштрихованная область — треугольник между центрами окружностей
            PointF[] triangle = { c1, c2, c3 };
            g.FillPolygon(brush, triangle);

            // Отображаем информацию о масштабе
            string scaleInfo = $"Масштаб: {scale * 100:0}%";
            g.ResetTransform();
            g.DrawString(scaleInfo, new Font("Arial", 10), Brushes.Black, 10, 10);
        }

        private void PictureBox1_MouseWheel(object sender, MouseEventArgs e)
        {
            float zoomFactor = 1.1f;

            if (e.Delta > 0)
            {
                scale *= zoomFactor;
                if (scale > 5.0f) scale = 5.0f;
            }
            else
            {
                scale /= zoomFactor;
                if (scale < 0.1f) scale = 0.1f; 
            }

            pictureBox1.Invalidate();
        }

        private void PictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                lastMousePos = e.Location;
            }
        }

        private void PictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                translation.X += e.X - lastMousePos.X;
                translation.Y += e.Y - lastMousePos.Y;
                lastMousePos = e.Location;
                pictureBox1.Invalidate();
            }
        }

        private void PictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            pictureBox1.Invalidate();
        }
    }
}