using System;
using System.Drawing;

namespace GeometryLib
{
    public class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle() : base() {} 

        public Circle(int x, int y, double radius, Color color) : base(x, y, color)
        {
            Radius = radius;
        }
        public override double CalculateArea() => Math.PI * Radius * Radius;

        public override void Draw(Graphics g)
        {
            using (Brush b = new SolidBrush(FillColor))
                g.FillEllipse(b, X - (int)Radius, Y - (int)Radius, (int)Radius * 2, (int)Radius * 2);
        }
    }
}