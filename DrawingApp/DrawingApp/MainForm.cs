using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DrawingApp.Models; // пространство имён для наших классов фигур

namespace DrawingApp
{
    public partial class MainForm : Form
    {
        // Списки фигур и стеки для Undo/Redo
        private List<Shape> shapes = new List<Shape>();
        private Stack<Shape> undoStack = new Stack<Shape>();
        private Stack<Shape> redoStack = new Stack<Shape>();

        // Переменные для рисования
        private Shape currentShape = null;
        private bool isDrawing = false;
        private Point startPoint;
        private List<Point> polylinePoints = new List<Point>();
        private string currentTool = "Line"; // По умолчанию отрезок

        // Текущие параметры рисования
        private Color currentPenColor = Color.Black;
        private Color currentFillColor = Color.Transparent;
        private float currentPenWidth = 2;

        public MainForm()
        {
            InitializeComponent();

            // Подписка на события мыши на панели рисования
            canvasPanel.MouseDown += canvasPanel_MouseDown;
            canvasPanel.MouseMove += canvasPanel_MouseMove;
            canvasPanel.MouseUp += canvasPanel_MouseUp;
            canvasPanel.MouseDoubleClick += canvasPanel_MouseDoubleClick;
            canvasPanel.Paint += canvasPanel_Paint;

            // Подписка на кнопки ToolStrip
            btnPenColor.Click += btnPenColor_Click;
            btnFillColor.Click += btnFillColor_Click;
            tbPenWidth.TextChanged += tbPenWidth_TextChanged;
            btnCopy.Click += btnCopy_Click;
            btnUndo.Click += btnUndo_Click;
            btnRedo.Click += btnRedo_Click;

            // Подписка на пункты выпадающего меню выбора фигур
            foreach (ToolStripMenuItem item in ddbShapes.DropDownItems)
                item.Click += shapeMenuItem_Click;

            // Установка начального инструмента
            currentTool = "Line";
        }

        // ------------------------------------------------------------
        // Обработчики событий мыши на canvasPanel
        // ------------------------------------------------------------

        private void canvasPanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                switch (currentTool)
                {
                    case "Line":
                    case "Rectangle":
                    case "Ellipse":
                        isDrawing = true;
                        startPoint = e.Location;
                        // Создаём временную фигуру соответствующего типа
                        switch (currentTool)
                        {
                            case "Line":
                                currentShape = new Line { Start = startPoint, End = startPoint };
                                break;
                            case "Rectangle":
                                currentShape = new RectangleShape { Rect = new Rectangle(startPoint, Size.Empty) };
                                break;
                            case "Ellipse":
                                currentShape = new Ellipse { Rect = new Rectangle(startPoint, Size.Empty) };
                                break;
                        }
                        // Применяем текущие параметры
                        if (currentShape != null)
                        {
                            currentShape.PenColor = currentPenColor;
                            currentShape.PenWidth = currentPenWidth;
                            currentShape.FillColor = currentFillColor;
                        }
                        break;

                    case "Polyline":
                    case "Polygon":
                        polylinePoints.Add(e.Location);
                        if (polylinePoints.Count == 1)
                            isDrawing = true;
                        CreateTempPolyShape();
                        canvasPanel.Invalidate();
                        break;
                }
            }
            else if (e.Button == MouseButtons.Right && (currentTool == "Polyline" || currentTool == "Polygon"))
            {
                // Завершение ломаной/многоугольника правой кнопкой
                FinishPolyShape();
            }
        }

        private void canvasPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;

            switch (currentTool)
            {
                case "Line":
                    if (currentShape is Line line)
                    {
                        line.End = e.Location;
                        canvasPanel.Invalidate();
                    }
                    break;
                case "Rectangle":
                    if (currentShape is RectangleShape rectShape)
                    {
                        rectShape.Rect = GetRectangle(startPoint, e.Location);
                        canvasPanel.Invalidate();
                    }
                    break;
                case "Ellipse":
                    if (currentShape is Ellipse ellipse)
                    {
                        ellipse.Rect = GetRectangle(startPoint, e.Location);
                        canvasPanel.Invalidate();
                    }
                    break;
                case "Polyline":
                case "Polygon":
                    CreateTempPolyShape(e.Location);
                    canvasPanel.Invalidate();
                    break;
            }
        }

        private void canvasPanel_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && isDrawing)
            {
                switch (currentTool)
                {
                    case "Line":
                    case "Rectangle":
                    case "Ellipse":
                        if (currentShape != null)
                        {
                            shapes.Add(currentShape);
                            undoStack.Push(currentShape);
                            redoStack.Clear();
                            currentShape = null;
                        }
                        isDrawing = false;
                        canvasPanel.Invalidate();
                        break;
                }
            }
        }

        private void canvasPanel_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (currentTool == "Polyline" || currentTool == "Polygon")
                FinishPolyShape();
        }

        private void canvasPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            // Рисуем все готовые фигуры
            foreach (var shape in shapes)
                shape.Draw(e.Graphics);
            // Рисуем текущую фигуру (предпросмотр)
            currentShape?.Draw(e.Graphics);
        }

        // ------------------------------------------------------------
        // Вспомогательные методы для рисования
        // ------------------------------------------------------------

        private Rectangle GetRectangle(Point p1, Point p2)
        {
            int x = Math.Min(p1.X, p2.X);
            int y = Math.Min(p1.Y, p2.Y);
            int width = Math.Abs(p1.X - p2.X);
            int height = Math.Abs(p1.Y - p2.Y);
            return new Rectangle(x, y, width, height);
        }

        private void CreateTempPolyShape(Point? mousePos = null)
        {
            if (polylinePoints.Count == 0)
            {
                currentShape = null;
                return;
            }

            if (currentTool == "Polyline")
            {
                var poly = new Polyline();
                poly.Points.AddRange(polylinePoints);
                if (mousePos.HasValue)
                    poly.Points.Add(mousePos.Value);
                poly.PenColor = currentPenColor;
                poly.PenWidth = currentPenWidth;
                currentShape = poly;
            }
            else if (currentTool == "Polygon")
            {
                var polygon = new Polygon();
                polygon.Points.AddRange(polylinePoints);
                // Для многоугольника предпросмотр без замыкания
                polygon.PenColor = currentPenColor;
                polygon.PenWidth = currentPenWidth;
                polygon.FillColor = currentFillColor;
                currentShape = polygon;
            }
        }

        private void FinishPolyShape()
        {
            if (polylinePoints.Count < (currentTool == "Polygon" ? 3 : 2))
            {
                polylinePoints.Clear();
                isDrawing = false;
                currentShape = null;
                canvasPanel.Invalidate();
                return;
            }

            Shape finalShape = null;
            if (currentTool == "Polyline")
            {
                var poly = new Polyline();
                poly.Points.AddRange(polylinePoints);
                poly.PenColor = currentPenColor;
                poly.PenWidth = currentPenWidth;
                finalShape = poly;
            }
            else if (currentTool == "Polygon")
            {
                var polygon = new Polygon();
                polygon.Points.AddRange(polylinePoints);
                polygon.PenColor = currentPenColor;
                polygon.PenWidth = currentPenWidth;
                polygon.FillColor = currentFillColor;
                finalShape = polygon;
            }

            if (finalShape != null)
            {
                shapes.Add(finalShape);
                undoStack.Push(finalShape);
                redoStack.Clear();
            }

            polylinePoints.Clear();
            isDrawing = false;
            currentShape = null;
            canvasPanel.Invalidate();
        }

        private void ResetDrawing()
        {
            isDrawing = false;
            currentShape = null;
            polylinePoints.Clear();
            canvasPanel.Invalidate();
        }

        // ------------------------------------------------------------
        // Обработчики кнопок и элементов управления
        // ------------------------------------------------------------

        private void shapeMenuItem_Click(object sender, EventArgs e)
        {
            var item = sender as ToolStripMenuItem;
            if (item == null) return;

            switch (item.Text)
            {
                case "Отрезок":
                    currentTool = "Line";
                    break;
                case "Ломаная":
                    currentTool = "Polyline";
                    break;
                case "Прямоугольник":
                    currentTool = "Rectangle";
                    break;
                case "Эллипс":
                    currentTool = "Ellipse";
                    break;
                case "Многоугольник":
                    currentTool = "Polygon";
                    break;
            }
            ResetDrawing();
        }

        private void btnPenColor_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = currentPenColor;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
                currentPenColor = colorDialog1.Color;
        }

        private void btnFillColor_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = currentFillColor;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
                currentFillColor = colorDialog1.Color;
        }

        private void tbPenWidth_TextChanged(object sender, EventArgs e)
        {
            if (float.TryParse(tbPenWidth.Text, out float width) && width > 0)
                currentPenWidth = width;
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (shapes.Count == 0) return;
            var last = shapes[shapes.Count - 1];
            var copy = last.Clone();

            // Смещаем копию на 20 пикселей вправо и вниз
            if (copy is Line line)
            {
                line.Start = new Point(line.Start.X + 20, line.Start.Y + 20);
                line.End = new Point(line.End.X + 20, line.End.Y + 20);
            }
            else if (copy is RectangleShape rect)
            {
                rect.Rect = new Rectangle(rect.Rect.X + 20, rect.Rect.Y + 20, rect.Rect.Width, rect.Rect.Height);
            }
            else if (copy is Ellipse ellipse)
            {
                ellipse.Rect = new Rectangle(ellipse.Rect.X + 20, ellipse.Rect.Y + 20, ellipse.Rect.Width, ellipse.Rect.Height);
            }
            else if (copy is Polyline poly)
            {
                for (int i = 0; i < poly.Points.Count; i++)
                    poly.Points[i] = new Point(poly.Points[i].X + 20, poly.Points[i].Y + 20);
            }
            else if (copy is Polygon polygon)
            {
                for (int i = 0; i < polygon.Points.Count; i++)
                    polygon.Points[i] = new Point(polygon.Points[i].X + 20, polygon.Points[i].Y + 20);
            }

            shapes.Add(copy);
            undoStack.Push(copy);
            redoStack.Clear();
            canvasPanel.Invalidate();
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            if (undoStack.Count > 0)
            {
                var last = undoStack.Pop();
                shapes.Remove(last);
                redoStack.Push(last);
                canvasPanel.Invalidate();
            }
        }

        private void btnRedo_Click(object sender, EventArgs e)
        {
            if (redoStack.Count > 0)
            {
                var last = redoStack.Pop();
                shapes.Add(last);
                undoStack.Push(last);
                canvasPanel.Invalidate();
            }
        }
    }
}