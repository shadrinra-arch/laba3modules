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
        private IShapeFactory _factory;   // текущая фабрика
        private Brush _brush;             // текущий цвет

        public MainWindow()
        {
            InitializeComponent();
            // по умолчанию выбираем первый элемент
            cbColors.SelectedIndex = 0;
        }

        #region Абстрактная фабрика

        // Интерфейс фабрики, объявляющий методы создания всех трёх фигур
        interface IShapeFactory
        {
            IShape CreateCircle();
            IShape CreateSquare();
            IShape CreateTriangle();
        }

        // Общий интерфейс для всех фигур
        interface IShape
        {
            void Draw(Canvas canvas, Brush brush, double x, double y);
        }

        // ----------------- Конкретные фигуры -----------------
        class Circle : IShape
        {
            public void Draw(Canvas canvas, Brush brush, double x, double y)
            {
                var e = new Ellipse
                {
                    Fill = brush,
                    Width = 100,
                    Height = 100
                };
                Canvas.SetLeft(e, x);
                Canvas.SetTop(e, y);
                canvas.Children.Add(e);
            }
        }

        class Square : IShape
        {
            public void Draw(Canvas canvas, Brush brush, double x, double y)
            {
                var r = new Rectangle
                {
                    Fill = brush,
                    Width = 100,
                    Height = 100
                };
                Canvas.SetLeft(r, x);
                Canvas.SetTop(r, y);
                canvas.Children.Add(r);
            }
        }

        class Triangle : IShape
        {
            public void Draw(Canvas canvas, Brush brush, double x, double y)
            {
                var t = new Polygon
                {
                    Fill = brush,
                    Points = new PointCollection
                    {
                        new Point(50 + x, y),
                        new Point(x, 100 + y),
                        new Point(100 + x, 100 + y)
                    }
                };
                Canvas.SetLeft(t, x);
                Canvas.SetTop(t, y);
                canvas.Children.Add(t);
            }
        }

        // ----------------- Конкретные фабрики -----------------
        class RedFactory : IShapeFactory
        {
            public IShape CreateCircle() => new Circle();
            public IShape CreateSquare() => new Square();
            public IShape CreateTriangle() => new Triangle();
        }

        class BlueFactory : IShapeFactory
        {
            public IShape CreateCircle() => new Circle();
            public IShape CreateSquare() => new Square();
            public IShape CreateTriangle() => new Triangle();
        }

        class GreenFactory : IShapeFactory
        {
            public IShape CreateCircle() => new Circle();
            public IShape CreateSquare() => new Square();
            public IShape CreateTriangle() => new Triangle();
        }

        class LightThemeFactory : IShapeFactory
        {
            public IShape CreateCircle() => new Circle();
            public IShape CreateSquare() => new Square();
            public IShape CreateTriangle() => new Triangle();
        }

        class DarkThemeFactory : IShapeFactory
        {
            public IShape CreateCircle() => new Circle();
            public IShape CreateSquare() => new Square();
            public IShape CreateTriangle() => new Triangle();
        }

        class ColorfulThemeFactory : IShapeFactory
        {
            public IShape CreateCircle() => new Circle();
            public IShape CreateSquare() => new Square();
            public IShape CreateTriangle() => new Triangle();
        }

        #endregion

        // -----------------------------------------------------------------
        // Обработчик изменения выбранного цвета
        private void OnColorChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbColors.SelectedItem is ComboBoxItem item && item.Content is string name)
            {
                // 1️⃣ Выбираем нужную фабрику и кисть
                switch (name)
                {
                    case "Красный":
                        _factory = new RedFactory();
                        _brush = Brushes.Red;
                        break;
                    case "Синий":
                        _factory = new BlueFactory();
                        _brush = Brushes.Blue;
                        break;
                    case "Зелёный":
                        _factory = new GreenFactory();
                        _brush = Brushes.Green;
                        break;
                    case "Light Theme":
                        _factory = new LightThemeFactory();
                        _brush = Brushes.LightGray;
                        break;
                    case "Dark Theme":
                        _factory = new DarkThemeFactory();
                        _brush = Brushes.DarkSlateGray;
                        break;
                    case "Colorful Theme":
                        _factory = new ColorfulThemeFactory();
                        // пример «цветного» градиентного кисти
                        _brush = new LinearGradientBrush(
                                    new GradientStopCollection
                                    {
                                        new GradientStop(Colors.Red,   0.0),
                                        new GradientStop(Colors.Yellow,0.33),
                                        new GradientStop(Colors.Lime,  0.66),
                                        new GradientStop(Colors.Cyan,  1.0)
                                    },
                                    45);
                        break;
                    default:
                        _factory = null;
                        _brush = Brushes.Black;
                        break;
                }

                // 2️⃣ Очищаем холст и рисуем новые фигуры
                RedrawAll();
            }
        }

        // -----------------------------------------------------------------
        private void RedrawAll()
        {
            canvas.Children.Clear();
            if (_factory == null) return;

            // Позиции, чтобы фигуры не перекрывались
            double startX = 20;
            double startY = 20;
            double stepX = 130; // расстояние по горизонтали

            // Круг
            var circle = _factory.CreateCircle();
            circle.Draw(canvas, _brush, startX, startY);

            // Квадрат
            var square = _factory.CreateSquare();
            square.Draw(canvas, _brush, startX + stepX, startY);

            // Треугольник
            var triangle = _factory.CreateTriangle();
            triangle.Draw(canvas, _brush, startX + 2 * stepX, startY);
        }
    }
}