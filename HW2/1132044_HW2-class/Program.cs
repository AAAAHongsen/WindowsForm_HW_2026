using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1132044_HW2
{
    class Triangle
    {
        private double a = 0, b = 0, c = 0;
        public void SetLengths(double a, double b, double c)
        {
            double[] sides = { a, b, c };
            Array.Sort(sides);
            this.a = sides[0];
            this.b = sides[1];
            this.c = sides[2];
        }
        public bool IsTriangle
        {
            get
            {
                return (a > 0 && b > 0 && c > 0 && (a + b > c));
            }
        }
        public int TriangleType()
        {
            if (!IsTriangle) { return -1; }
            if ((c * c) == ((a * a) + (b * b))) { return 0; } //Console.WriteLine("這是：直角三角形");
            else if ((c * c) > ((a * a) + (b * b))) { return 1; } //Console.WriteLine("這是：鈍角三角形");
            else { return 2; } //Console.WriteLine("這是：銳角三角形");
        }
        public void ShowTriangle()
        {
            Console.WriteLine($"排序：{a} <= {b} <= {c}");
            switch(TriangleType())
            {
                case 0: 
                    Console.WriteLine("這是：直角三角形\n");
                    break;
                case 1:
                    Console.WriteLine("這是：鈍角三角形\n");
                    break;
                case 2:
                    Console.WriteLine("這是：銳角三角形\n");
                    break;
                case -1:
                    Console.WriteLine("這不是一個三角形\n");
                    break;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Triangle A = new Triangle();
            A.SetLengths(3, 4, 5);
            A.ShowTriangle();
            A.SetLengths(2, 2, 2);
            A.ShowTriangle();
            A.SetLengths(2, 2, 3);
            A.ShowTriangle();
            A.SetLengths(2, 2, 5);
            A.ShowTriangle();
        }
    }
}
