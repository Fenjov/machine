using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("-Автосалон AUDI-");
            
            int s5 = 45000;
            int s6 = 60000;
            int s7 = 70000;
            int Q5 = 75000;
            int Q8 = 90000;

            Console.WriteLine("Audi S5 - 45000$");
            Console.WriteLine("Audi S6 - 60000$");
            Console.WriteLine("Audi S7 - 70000$");
            Console.WriteLine("Audi Q5 - 75000$");
            Console.WriteLine("Audi Q8 - 90000$");

            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.Write("Введіть кількість Audi S5:");
            int numberS5 = int.Parse(Console.ReadLine());
            Console.Write("Введіть кількість Audi S6:");
            int numberS6 = int.Parse(Console.ReadLine());
            Console.Write("Введіть кількість Audi S7:");
            int numberS7 = int.Parse(Console.ReadLine());
            Console.Write("Введіть кількість Audi Q5:");
            int numberQ5 = int.Parse(Console.ReadLine());
            Console.Write("Введіть кількість Audi Q8:");
            int numberQ8 = int.Parse(Console.ReadLine());

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.;
            int all = s5* numberS5 + s6* numberS6 + s7* numberS7 + Q5* numberQ5 + Q8* numberQ8;
            Console.WriteLine("Загальеа сумма: "+all + "$");

            Random rnd = new Random();
            int number = rnd.Next(15, 30);
            double price = (all * number) / 100;

            double korin = Math.Sqrt(all);

            Console.WriteLine($"Квадратний корінь з {all}$ = {korin}");

            Console.WriteLine("Знижка: "+ number + "%");

            Console.WriteLine("Сума зі знижкою: "+ price+"$");

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("-Кількість покупок-");
            Console.WriteLine("Загальна кількість Audi S5:"+ numberS5);
            Console.WriteLine("Загальна кількість Audi S6:" + numberS6);
            Console.WriteLine("Загальна кількість Audi S7:" + numberS7);
            Console.WriteLine("Загальна кількість Audi Q5:" + numberQ5);
            Console.WriteLine("Загальна кількість Audi Q8:" + numberQ8);

            Console.ForegroundColor = ConsoleColor.DarkGray;

        }
    }

}

