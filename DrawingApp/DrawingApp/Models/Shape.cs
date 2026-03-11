using System.Drawing;

namespace DrawingApp.Models
{
    public abstract class Shape
    {
        public Color PenColor { get; set; } = Color.Black;
        public float PenWidth { get; set; } = 2;
        public Color FillColor { get; set; } = Color.Transparent;

        public abstract void Draw(Graphics g);
        public abstract Shape Clone();
    }
}