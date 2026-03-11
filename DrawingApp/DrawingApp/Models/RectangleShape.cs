using System.Drawing;

namespace DrawingApp.Models
{
    public class RectangleShape : Shape
    {
        public Rectangle Rect { get; set; }

        public override void Draw(Graphics g)
        {
            using var pen = new Pen(PenColor, PenWidth);
            if (FillColor != Color.Transparent)
            {
                using var brush = new SolidBrush(FillColor);
                g.FillRectangle(brush, Rect);
            }
            g.DrawRectangle(pen, Rect);
        }

        public override Shape Clone()
        {
            return new RectangleShape
            {
                Rect = Rect,
                PenColor = PenColor,
                PenWidth = PenWidth,
                FillColor = FillColor
            };
        }
    }
}