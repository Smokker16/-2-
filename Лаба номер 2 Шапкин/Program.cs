using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Лаба_номер_2_Шапкин
{
    class Точка// 1. Базовый класс "Точка"
    {
        public double X { get; set; }
        public int Y { get; set; }
        public Точка(double x, int y) // Конструктор
        {
            X = x;
            Y = y;
        }
        public virtual void Показать()  // Метод Показать() - виртуальный, чтобы его можно было переопределить в потомках
        {
            Console.WriteLine($"Точка: X={X}, Y={Y}");
        }
        public virtual void Нарисовать()// Метод Нарисовать() - виртуальный
        {
            Console.WriteLine("рисуем точку");
        }
    }
    class ЦветнаяТочка : Точка// 2. Производный класс "Цветная точка" (наследуется от Точка)
    {
        public string Цвет { get; set; }// Дополнительное свойство
        public ЦветнаяТочка(double x, int y, string color) : base(x, y)// Конструктор, вызывающий конструктор базового класса (base)
        {
            Цвет = color;
        }
        public override void Показать()// Переопределение метода Показать()
        {
            Console.WriteLine($"Цветная точка: X={X}, Y={Y}, Цвет={Цвет}");
        }
        public override void Нарисовать()// Переопределение метода Нарисовать()
        {
            Console.WriteLine($"Рисуем {Цвет} точку");
        }
    }
    class ТрехмернаяТочка : Точка// 3. Производный класс "Трехмерная точка" (наследуется от Точка)
    {
        public double Z { get; set; }// Дополнительное свойство
        public ТрехмернаяТочка(double x, int y, double z) : base(x, y)// Конструктор
        {
            Z = z;
        }
        public override void Показать()// Переопределение метода Показать()
        {
            Console.WriteLine($"3D Точка: X={X}, Y={Y}, Z={Z}");
        }
        public override void Нарисовать()// Переопределение метода Нарисовать()
        {
            Console.WriteLine($"Координаты точки {X}, {Y}, {Z}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Точка> фигуры = new List<Точка>();// 4. Создание коллекции базового типа "Точка"
            Точка basePoint = new Точка(1.5, 10);// 4.a. Создание объектов
            ЦветнаяТочка colorPoint = new ЦветнаяТочка(5.0, 20, "Красная");
            ТрехмернаяТочка point3D = new ТрехмернаяТочка(3.3, 15, 7.8);
            фигуры.Add(basePoint);// 4.b. Сохранение в коллекцию
            фигуры.Add(colorPoint);
            фигуры.Add(point3D);

            Console.WriteLine("--- Результат работы методов Показать() ---");
            foreach (Точка item in фигуры)// 4.c. Вызов методов в цикле
            {
                item.Показать();
            }

            Console.WriteLine("\n--- Результат работы методов Нарисовать() ---");
            foreach (Точка item in фигуры)
            {
                item.Нарисовать();
            }

            Console.ReadLine();
        }
    }

}

