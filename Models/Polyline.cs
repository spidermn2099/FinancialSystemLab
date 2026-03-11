using System.Collections.Generic;
using System.Drawing;

namespace DrawingApp.Models
{
    public class Polyline : Shape
    {
        public List<Point> Points { get; set; } = new();

        public override void Draw(Graphics g)
        {
            if (Points.Count < 2) return;
            using var pen = new Pen(PenColor, PenWidth);
            for (int i = 0; i < Points.Count - 1; i++)
                g.DrawLine(pen, Points[i], Points[i + 1]);
        }

        public override Shape Clone()
        {
            var clone = new Polyline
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