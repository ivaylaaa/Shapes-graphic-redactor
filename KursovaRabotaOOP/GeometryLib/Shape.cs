using System.Drawing;
using System.Text.Json.Serialization;

namespace GeometryLib
{
    [JsonDerivedType(typeof(Circle), typeDiscriminator: "circle")]
    [JsonDerivedType(typeof(Rectangle), typeDiscriminator: "rect")]
    public abstract class Shape
    {
        public int X { get; set; }
        public int Y { get; set; }

        [JsonIgnore]
        public Color FillColor { get; set; }

        public string ColorName
        {
            get => FillColor.Name;
            set => FillColor = Color.FromName(value);
        }

        public Shape() { }

        public Shape(int x, int y, Color color)
        {
            X = x;
            Y = y;
            FillColor = color;
        }

        public virtual string GetInfo() => $"Позиция: ({X}, {Y}), Цвят: {FillColor.Name}";
        public abstract double CalculateArea();
        public abstract void Draw(Graphics g);
    }
}