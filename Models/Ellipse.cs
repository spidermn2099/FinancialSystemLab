using System.Drawing;

namespace DrawingApp.Models
{
    public class Ellipse : Shape
    {
        public Rectangle Rect { get; set; }

        public override void Draw(Graphics g)
        {
            using var pen = new Pen(PenColor, PenWidth);
            if (FillColor != Color.Transparent)
            {
                using var brush = new SolidBrush(FillColor);
                g.FillEllipse(brush, Rect);
            }
            g.DrawEllipse(pen, Rect);
        }

        public override Shape Clone()
        {
            return new Ellipse
            {
                Rect = Rect,
                PenColor = PenColor,
                PenWidth = PenWidth,
                FillColor = FillColor
            };
        }
    }
}