using System.Collections.Generic;
using System.Drawing;

namespace DrawingApp.Models
{
    public class Polygon : Shape
    {
        public List<Point> Points { get; set; } = new();

        public override void Draw(Graphics g)
        {
            if (Points.Count < 3) return;
            using var pen = new Pen(PenColor, PenWidth);
            if (FillColor != Color.Transparent)
            {
                using var brush = new SolidBrush(FillColor);
                g.FillPolygon(brush, Points.ToArray());
            }
            g.DrawPolygon(pen, Points.ToArray());
        }

        public override Shape Clone()
        {
            var clone = new Polygon
            {
                PenColor = PenColor,
                PenWidth = PenWidth,
                FillColor = FillColor
            };
            clone.Points.AddRange(Points);
            return clone;
        }
    }
}