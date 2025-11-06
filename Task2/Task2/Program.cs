using System;

namespace Task2
{
    // Define the Circle class
    class Circle
    {
        public const double PI = 3.14;

        //calculate the area
        public static double CalculateArea(double radius)
        {
            return PI * radius * radius;
        }

        // calculate the perimeter
        public static double CalculatePerimeter(double radius)
        {
            return 2 * PI * radius;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
 
            Console.Write("Enter the radius of the circle: ");
            double radius = Convert.ToDouble(Console.ReadLine());

            double area = Circle.CalculateArea(radius);
            double perimeter = Circle.CalculatePerimeter(radius);

            Console.WriteLine($"Area of the circle = {area}");
            Console.WriteLine($"Perimeter of the circle = {perimeter}");
        }
    }
}

