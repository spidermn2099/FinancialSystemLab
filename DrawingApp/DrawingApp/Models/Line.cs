using System.Drawing;

namespace DrawingApp.Models
{
    public class Line : Shape
    {
        public Point Start { get; set; }
        public Point End { get; set; }

        public override void Draw(Graphics g)
        {
            using var pen = new Pen(PenColor, PenWidth);
            g.DrawLine(pen, Start, End);
        }

        public override Shape Clone()
        {
            return new Line
            {
                Start = Start,
                End = End,
                PenColor = PenColor,
                PenWidth = PenWidth,
                FillColor = FillColor
            };
        }
    }
}