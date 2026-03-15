using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//解二元一次方程式，使用者在主控台視窗輸入兩組線性方程式的係數
namespace _1132044_HW1_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //輸入
            Console.WriteLine("輸入 a1 , b1 , c1：");
            double a1 = double.Parse(Console.ReadLine()), b1 = double.Parse(Console.ReadLine()), c1 = double.Parse(Console.ReadLine());
            Console.WriteLine("輸入 a2 , b2 , c2：");
            double a2 = double.Parse(Console.ReadLine()), b2 = double.Parse(Console.ReadLine()), c2 = double.Parse(Console.ReadLine());

            //行列式
            double D = (a1 * b2) - (a2 * b1);
            double Dx = (c1 * b2) - (c2 * b1);
            double Dy = (a1 * c2) - (a2 * c1);
            
            if (D != 0)
            {
                Console.WriteLine($"D = {D} , Dx = {Dx} , Dy = {Dy}\n");
                Console.WriteLine("有唯一解：");
                Console.WriteLine($"x = {Math.Round(Dx / D, 3)}");
                Console.WriteLine($"y = {Math.Round(Dy / D, 3)}");
            }
            else if (D == 0 && Dx == 0 && Dy == 0)
            {
                Console.WriteLine("無限多解");
            }
            else if (D == 0 && (Dx != 0 || Dy != 0))
            {
                Console.WriteLine("無解");
            }
        }
    }
}