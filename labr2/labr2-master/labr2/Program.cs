using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labr2
{
   
             class Point
        {
            // Свойства
            public double X { get; set; }
            public double Y { get; set; }

            // Конструктор
            public Point(double x, double y)
            {
                X = x;
                Y = y;
            }

            // Метод Показать()
            public virtual void Show()
            {
                Console.WriteLine($"Точка: X={X}, Y={Y}");
            }

            // Метод Нарисовать()
            public virtual void Draw()
            {
                Console.WriteLine("Рисуем точку");
            }
        }

        // Производный класс Цветная точка
        class ColoredPoint : Point
        {
            // Дополнительное свойство
            public string Color { get; set; }

            // Конструктор
            public ColoredPoint(double x, double y, string color) : base(x, y)
            {
                Color = color;
            }

            // Переопределенный метод Показать()
            public override void Show()
            {
                Console.WriteLine($"Цветная точка: X={X}, Y={Y}, Цвет={Color}");
            }

            // Переопределенный метод Нарисовать()
            public override void Draw()
            {
                Console.WriteLine($"Рисуем {Color} точку");
            }
        }

        // Производный класс Трехмерная точка
        class Point3D : Point
        {
            // Дополнительное свойство
            public double Z { get; set; }

            // Конструктор
            public Point3D(double x, double y, double z) : base(x, y)
            {
                Z = z;
            }

            // Переопределенный метод Показать()
            public override void Show()
            {
                Console.WriteLine($"Трехмерная точка: X={X}, Y={Y}, Z={Z}");
            }

            // Переопределенный метод Нарисовать()
            public override void Draw()
            {
                Console.WriteLine($"Координаты точки {X}, {Y}, {Z}");
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                // Создаем объекты (экземпляры) классов
                Point point1 = new Point(2, 3);
                ColoredPoint point2 = new ColoredPoint(5, 7, "красный");
                Point3D point3 = new Point3D(1, 4, 8);

                // Сохраняем их в коллекции (используем базовый тип Point для полиморфизма)
                List<Point> points = new List<Point> { point1, point2, point3 };

                // В цикле вызываем переопределенные методы
                foreach (Point p in points)
                {
                    p.Show();
                    p.Draw();
                    Console.WriteLine(); // Пустая строка для разделения вывода
                }

                Console.ReadLine();
            }
        }
    }

    

