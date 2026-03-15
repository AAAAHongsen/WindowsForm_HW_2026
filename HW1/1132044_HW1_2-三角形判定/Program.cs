using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//輸入三角形的三邊長，判斷此三角形為鈍角、銳角或直角三角形
namespace _1132044_HW1_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //輸入
            Console.WriteLine("輸入三角形三邊長：");
            double a = double.Parse(Console.ReadLine()), b = double.Parse(Console.ReadLine()), c = double.Parse(Console.ReadLine());

            //排序
            double temp = 0;
            if (a > b) { temp = a; a = b; b = temp; }
            if (b > c) { temp = b; b = c; c = temp; }
            if (a > b) { temp = a; a = b; b = temp; }
            Console.WriteLine($"{a} <= {b} <= {c}\n");

            bool isTri = (a > 0 && b > 0 && c > 0 && (a + b > c));
            double almRightAngle = Math.Round(Math.Abs((c * c - (a * a + b * b)) / (a * a + b * b))*100,2);

            //餘弦定理
            if (isTri)
            {
                if ((c * c) == ((a * a) + (b * b))) { Console.WriteLine("這是：直角三角形"); }
                else if ((c * c) < ((a * a) + (b * b))) { Console.WriteLine("這是：銳角三角形"); }
                else if ((c * c) > ((a * a) + (b * b))) { Console.WriteLine("這是：鈍角三角形"); }
                //近似直角
                if (almRightAngle !=0 && almRightAngle <= 0.5) { Console.WriteLine($"但 幾乎是直角三角形（誤差約{almRightAngle}%）"); }
                else if (almRightAngle != 0 && almRightAngle <= 1) { Console.WriteLine($"但 近似直角三角形（誤差約{almRightAngle}%）"); }
                else if (almRightAngle != 0 && almRightAngle <= 2) { Console.WriteLine($"但 粗略近似直角三角形（誤差約{almRightAngle}%）"); }
            }
            else Console.WriteLine("無法組成三角形");
        }
    }
}
