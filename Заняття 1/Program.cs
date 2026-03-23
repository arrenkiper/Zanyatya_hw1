using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Заняття_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.Unicode;
            Console.OutputEncoding = Encoding.Unicode;

            // 1. Програма, яка зчитує по черзі два числа з консолі та після підрахунку виводить результат на екран.
            
            Console.Write("Введіть перше число: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введіть друге число: ");
            double b = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine(a + " * " + b + "^2" + " = " + (a * Math.Pow(b, 2)));
            
            // 2. Користувач вводить кількість днів, ви маєте порахувати і вивести на екран скільки це тижнів та днів.
            
            Console.Write("Введіть кількість днів: ");
            int number = Convert.ToInt32(Console.ReadLine());
            int days = number % 7;
            int weeks = (number - days) / 7;
            Console.WriteLine("Кількість тижнів: " + weeks + " та кількість днів: " + days);
            
            // 3. Користувач вводить будь яке довільне число та отримує 12% від цього числа.
            
            Console.Write("Введіть довільне число: ");
            double anyNumber = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Дванадцять відсотків від числа: " + anyNumber + " = " + anyNumber * 0.12);
            

            // 4. Написати конвертер метричних одиниць в імперські (кілометр -> миля, кілограм->фунт, літр->галон)
            
            Console.Write("Введіть відстань в кілометрах: ");
            double kilometers = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введіть вагу в кілограмах якогось предмету: ");
            double kilograms = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введіть кількість якоїсь рідини в літрах: ");
            double liters = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine($"Відстань в милях {kilometers * 0.6214} \nВага в фунтах {kilograms * 2.205} \nРідина в галонах {liters / 3.785}");
            

            // 5. Запитати у користувача ім’я та рік народження, після цього порахувати його вік.

            Console.Write("Введіть ваше ім'я: ");
            string name = Convert.ToString(Console.ReadLine());

            Console.Write("Введіть ваш рік народження: ");
            int birthYear = Convert.ToInt32(Console.ReadLine());
            int age = 2026 - birthYear;

            Console.WriteLine("Вітаю " + name + " вам вже є " + age + " років або скоро буде.");
        }
    }
}
