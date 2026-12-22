
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        // Часть 1.

        Console.WriteLine("Часть 1. Простые переменные и вывод");

        // 1. 
        string name = "Александр";
        Console.WriteLine(name);

        // 2.
        int age = 19;
        Console.WriteLine(age);

        // 3.
        double price = 19.99;
        Console.WriteLine(price);

        // 4.
        bool is_student = true;
        Console.WriteLine(is_student);

        // 5. 
        object result = null;
        Console.WriteLine(result == null ? "null" : result);


        // Часть 2.

        Console.WriteLine("\nЧасть 2. Математические операции");

        // 6.
        int a = 5;
        int b = 3;
        Console.WriteLine(a + b);

        // 7.
        int x = 10;
        int y = 4;
        Console.WriteLine(x - y);

        // 8.
        int num1 = 7;
        int num2 = 8;
        Console.WriteLine(num1 * num2);

        // 9.
        double dividend = 20;
        double divisor = 4;
        Console.WriteLine(dividend / divisor);

        // 10.
        Console.WriteLine(17 / 5);

        // 11.
        Console.WriteLine(17 % 5);

        // 13.
        Console.WriteLine(10 + 5 * 2);

        // 14.
        Console.WriteLine((10 + 5) * 2);

        // 15.
        int counter = 0;
        counter++;
        Console.WriteLine(counter);


        // Часть 3. 

        Console.WriteLine("\nЧасть 3. Работа со строками");

        // 16. 
        string greeting = "Привет, ";
        string user_name = "Анна";
        Console.WriteLine(greeting + user_name);

        // 17. 
        string line = "-";
        Console.WriteLine(new string('-', 20));

        // 18. 
        string word = "Программирование";
        Console.WriteLine(word[0]);
        Console.WriteLine(word[word.Length - 1]);

        // 19. 
        Console.WriteLine(word.Substring(2, 5));

        // 20.
        Console.WriteLine(word.Length);


        // Часть 4.

        Console.WriteLine("\nЧасть 4. Преобразование типов");

        // 21.
        int year = 2024;
        string yearText = year.ToString();
        Console.WriteLine("Текущий год: " + yearText);

        // 22.
        string str_number = "42";
        int number = int.Parse(str_number);
        Console.WriteLine(number + 10);

        // 23.
        string str_float = "3.14";
        double float_number = double.Parse(
            str_float, CultureInfo.InvariantCulture);
        Console.WriteLine(float_number * 2);

        // 24.
        int trueNumber = Convert.ToInt32(true);
        int falseNumber = Convert.ToInt32(false);

        Console.WriteLine(trueNumber);
        Console.WriteLine(falseNumber);

        // 25.
        string boolText = true.ToString();
        Console.WriteLine(boolText);


        // Часть 5.

        Console.WriteLine("\nЧасть 5. Комплексные задания");

        // 26.
        string item = "кофе";
        double cost = 2.5;

        Console.WriteLine("Чашка " + item + " стоит " +
            cost.ToString("0.0", CultureInfo.InvariantCulture) + " евро.");

        // 27.
        Console.WriteLine($"Чашка {item} стоит " +
            $"{cost.ToString("0.0", CultureInfo.InvariantCulture)} евро.");

        // 28.
        int length = 15;
        int width = 4;
        int area = length * width;

        Console.WriteLine("Площадь прямоугольника: " + area);

        // 29.
        num1 = 10;
        num2 = 20;
        int num3 = 45;

        double average = (num1 + num2 + num3) / 3.0;

        Console.WriteLine("Среднее арифметическое: " + average);

        // 30.
        string poem = @"Программирование - это интересно.
Каждый день узнаю что-то новое.
С каждым заданием становлюсь лучше.";

        Console.WriteLine(poem);
    }
}
