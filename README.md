# Классы и объекты

Задание: Угол задан с помощью целочисленных значений gradus - градусов, min - угловых минут, sec - угловых секунд. Реализовать класс, в котором указанные значения представлены в виде свойств. Для свойств предусмотреть проверку корректности данных. Класс должен содержать конструктор для установки начальных значений, а также метод ToRadians для перевода угла в радианы. Создать объект на основе разработанного класса. Осуществить использование объекта в программе.

Решение:
> ClassObject.cs
```
using System;

public class DegreeAngle
{
    private int gradus;
    private int min;
    private int sec;

    public int Gradus
    {
        get
        {
            return gradus;
        }

        set
        {
            if (value < 0 || value > 359)
            {
                throw new ArgumentOutOfRangeException("Градусы должны быть в диапазоне 0–359.");
            }

            else
            {
                gradus = value;
            }
        }
    }

    public int Min
    {
        get
        {
            return min;
        }

        set
        {
            if (value < 0 || value >= 60)
            {
                throw new ArgumentOutOfRangeException("Минуты должны быть в диапазоне 0–59.");
            }

            else
            {
                min = value;
            }
        }
    }

    public int Sec
    {
        get
        {
            return sec;
        }

        set
        {
            if (value < 0 || value >= 60)
            {
                throw new ArgumentOutOfRangeException("Секунды должны быть в диапазоне 0–59.");
            }
            else
            {
                sec = value;
            }
        }
    }

    public DegreeAngle(int gradus, int min, int sec)
    {
        Gradus = gradus;
        Min = min;
        Sec = sec;
    }

    public double ToRadians()
    {
        return (Gradus + Min / 60.0 + Sec / 3600.0) * Math.PI / 180.0;
    }
}

```
___
> Program.cs
```
using System;

namespace Task_1
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Введите градусы: ");
                int gradus = Convert.ToInt32(Console.ReadLine());

                Console.Write("Введите минуты: ");
                int min = Convert.ToInt32(Console.ReadLine());

                Console.Write("Введите секунды: ");
                int sec = Convert.ToInt32(Console.ReadLine());

                DegreeAngle degreeAngle = new DegreeAngle(gradus, min, sec);

                double radian = degreeAngle.ToRadians();
                Console.WriteLine("Угол в радианах: {0:F6}", radian);
            }

            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }

            catch (FormatException)
            {
                Console.WriteLine("Ошибка: нужно вводить только целые числа.");
            }

            Console.ReadKey();
        }
    }
}

```
