using System;

namespace Lab1
{
    class Programm
    {
        static void Main(string[] args)
        { 
            //Задание 1
            string game = "Medieval Dynasty";
            int cif = 8;
            double pi = 3.14;
            char fav_let = 'А';
            Console.WriteLine($"Любимая игра - {game}, Любимая цифра = {cif}, Число пи - {pi}, Любимая буква алфавита - {fav_let}");

            Console.WriteLine();

            //Задание 2
            Console.WriteLine("I");
            Console.WriteLine("need");
            Console.WriteLine("more");
            Console.WriteLine("power");

            Console.WriteLine();

            //Задание 3
            char k = '"';
            Console.WriteLine($"{k}Hello There{k}");

            Console.WriteLine();

            //Задание 4
            Console.Write("Стоимость монитора: ");
            int mon = int.Parse(Console.ReadLine());
            Console.Write("Стоимость системного блока: ");
            int sisb = int.Parse(Console.ReadLine());
            Console.Write("Стоимость клавиатуры: ");
            int klav = int.Parse(Console.ReadLine());
            Console.Write("Стоимость мыши: ");
            int mish = int.Parse(Console.ReadLine());
            int res = (mon + sisb + klav + mish) * 3;
            Console.WriteLine($"Стоимость 3-х компьютеров - {res}");

            Console.WriteLine();

            //Задание 5
            Console.Write("Число а: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Число b: ");
            int b = int.Parse(Console.ReadLine());
            var r = 3 * Math.Pow((a + b), 3) + 275 * Math.Pow(b, 2) - 127 * a - 41;
            Console.WriteLine(r);

            Console.WriteLine();

            //Задание 6
            char kav = '"';
            Console.Write("Введите свое имя: ");
            string name = Console.ReadLine();
            Console.Write("Введите свой возраст: ");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine($"{kav}Привет, {name}!{kav}");
            Console.WriteLine($"{kav}Сейчас тебе {age} лет.{kav}");
            Console.WriteLine($"{kav}В следующем году тебе будет {age + 1}.{kav}");

            Console.WriteLine();

            //Задание 7
            string name2 = "Влад";
            int age2 = 18;
            string city = "Волжский";
            Console.WriteLine($"Привет, {name2}! Тебе {age2} лет и ты живешь в городе {city}.");

            Console.WriteLine();

            //Задание 8
            char kv = '"';
            Console.Write("Введите температуру в градусах Цельсия: ");
            double cels = int.Parse(Console.ReadLine());
            var far = cels * 1.8 + 32;
            Console.WriteLine($"{kv}Температура: {far}°F{kv}");
        }
    }
}
