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
