using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace modu3
{
    public partial class MainWindow : Window
    {
        private ShapeFactory currentFactory;
        private Brush currentBrush;

        public MainWindow()
        {
            InitializeComponent();
        }

        public abstract class Shape
        {
            public abstract void Draw(Canvas canvas, Brush brush, double x, double y);
        }

        public class Circle : Shape
        {
            public override void Draw(Canvas canvas, Brush brush, double x, double y)
            {
                Ellipse ellipse = new Ellipse
                {
                    Fill = brush,
                    Width = 100,
                    Height = 100
                };
                Canvas.SetLeft(ellipse, x);
                Canvas.SetTop(ellipse, y);
                canvas.Children.Add(ellipse);
            }
        }

        public class Square : Shape
        {
            public override void Draw(Canvas canvas, Brush brush, double x, double y)
            {
                Rectangle rect = new Rectangle
                {
                    Fill = brush,
                    Width = 100,
                    Height = 100
                };
                Canvas.SetLeft(rect, x);
                Canvas.SetTop(rect, y);
                canvas.Children.Add(rect);
            }
        }

        public class Triangle : Shape
        {
            public override void Draw(Canvas canvas, Brush brush, double x, double y)
            {
                Polygon triangle = new Polygon
                {
                    Fill = brush,
                    Points = new PointCollection
                    {
                        new Point(50 + x, y),
                        new Point(x, 100 + y),
                        new Point(100 + x, 100 + y)
                    }
                };
                Canvas.SetLeft(triangle, x);
                Canvas.SetTop(triangle, y);
                canvas.Children.Add(triangle);
            }
        }

        public abstract class ShapeFactory
        {
            public abstract Shape CreateCircle();
            public abstract Shape CreateSquare();
            public abstract Shape CreateTriangle();
        }

        public class RedShapeFactory : ShapeFactory
        {
            public override Shape CreateCircle() => new Circle();
            public override Shape CreateSquare() => new Square();
            public override Shape CreateTriangle() => new Triangle();
        }


        private void OnColorChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedColor = (e.AddedItems[0] as ComboBoxItem)?.Content.ToString();
            canvas.Children.Clear();

            switch (selectedColor)
            {
                case "Красный":
                    currentFactory = new RedShapeFactory();
                    currentBrush = Brushes.Red;
                    break;
                case "Синий":
                    currentFactory = new RedShapeFactory();
                    currentBrush = Brushes.Blue;
                    break;
                case "Багряный":
                    currentFactory = new RedShapeFactory();
                    currentBrush = Brushes.Crimson;
                    break;
                case "Пурпурный":
                    currentFactory = new RedShapeFactory();
                    currentBrush = Brushes.Magenta;
                    break;
                   
                // добавьте остальные цвета по необходимости
                default:
                    currentFactory = null;
                    currentBrush = Brushes.Black;
                    break;
            }

            DrawShapes();
        }

        private void DrawShapes()
        {
            if (currentFactory == null) return;

            // Распределяем фигуры по разным позициям, чтобы не налипали
            double startX = 10;
            double startY = 10;
            double offsetX = 120; // расстояние между фигурами по горизонтали
            double offsetY = 0;   // по вертикали (можно изменить)

            // Рисуем фигуру 1
            var circle = currentFactory.CreateCircle();
            circle.Draw(canvas, currentBrush, startX, startY);

            // Рисуем фигуру 2
            var square = currentFactory.CreateSquare();
            square.Draw(canvas, currentBrush, startX + offsetX, startY);

            // Рисуем фигуру 3
            var triangle = currentFactory.CreateTriangle();
            triangle.Draw(canvas, currentBrush, startX + 2 * offsetX-130, startY);
        }
    }
}