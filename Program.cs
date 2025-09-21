using System.Threading.Channels;

namespace lab3dz
{
    enum TrafficLight
    {
        Red,
        Yellow,
        Green
    }
    enum OrderStatus
    {
        New,
        Processing,
        Shipped,
        Delivered
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задание 1");
            TrafficLight light = TrafficLight.Green;
            TrafficLight next = TrafficLight.Red;
            Console.WriteLine($"После {light} будет {next}");

            Console.WriteLine();
            Console.WriteLine("Задание 2");
            OrderStatus status = OrderStatus.New;
            if (status == OrderStatus.New || status == OrderStatus.Processing)
            {
                Console.WriteLine("Можно отменить");
            }
            else
            {
                Console.WriteLine("Нельзя отменить");
            }

            Console.WriteLine();
            Console.WriteLine("Задание 3");
            for (int i=10; i>=1; i--)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine();
            Console.WriteLine("Задание 4");
            for (int j=1;  j<=10; j++)
            {
                Console.WriteLine($"5*{j}={5*j}");
            }

            Console.WriteLine();
            Console.WriteLine("Задание 5");
            for (int j = 1; j <= 10; j++)
            {
                Console.WriteLine("Запомни: всего одна ошибка и ты ошибся.");
            }

            Console.WriteLine();
            Console.WriteLine("Задание 6");
            Console.WriteLine("Введите число ");
            int n=int.Parse(Console.ReadLine());
            for (int i=0; i<=n; i++)
            {
                int a = i * i;
                Console.WriteLine($"Квадрат числа {i} рфвет {a}");
            }

            Console.WriteLine();
            Console.WriteLine("Задание 7");
            Console.WriteLine("Введите предложение ");
            string pred=Console.ReadLine();
            Console.WriteLine("Введите число ");
            int count =int.Parse(Console.ReadLine());
            for (int i=0; i<=count; i++)
            {
                Console.WriteLine(pred);
            }

            Console.WriteLine();
            Console.WriteLine("Задание 8");
            for (int i = 0; i < 10; i++)
            {
                int num = int.Parse(Console.ReadLine());
                if (num % 2 != 0)
                {
                    Console.WriteLine("no");
                    return;
                }
            }
            Console.WriteLine("yes");


            Console.WriteLine();
            Console.WriteLine("Задание 9");
            Console.WriteLine("Добро пожаловать на стрельбище");
            Console.WriteLine("Введите 'Стоп', чтобы завершить");
            int x = 0;
            for (; ; )
            {
                Console.WriteLine("Нажмите Enter для выстрела");
                string input = Console.ReadLine();
                if (input == "Стоп")
                {
                    break;
                }
                Console.WriteLine("Выстрел совершен");
                x++;
            }
            Console.WriteLine("Cтрельба завершена");
            Console.WriteLine($"Израсходованно боеприпасов: {x}");
            }
        }
        }


           


