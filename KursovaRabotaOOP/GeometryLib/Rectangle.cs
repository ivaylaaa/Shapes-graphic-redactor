using System;
using System.Drawing;

namespace GeometryLib
{
    public class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(int x, int y, double w, double h, Color color) : base(x, y, color)
        {
            Width = w;
            Height = h;
        }

        public override double CalculateArea()
        {
            return Width * Height;
        }

        public override string GetInfo()
        {
            return $"[Правоъгълник] " + base.GetInfo() + $", Размер: {Width}x{Height}, Лице: {CalculateArea():F2}";
        }
        public override void Draw(Graphics g)
        {
            using (Brush b = new SolidBrush(FillColor))
            {
                g.FillRectangle(b, X, Y, (int)Width, (int)Height);
            }
        }
    }
}