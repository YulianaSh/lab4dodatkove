using System;
using System.Text;

namespace NonlinearEquations
{
    class Program
    {
        static double f(double x)
        {
            return x * x - 4;
        }

        static double NewtonMethod(double a, double b, double Eps, int Kmax)
        {
            double D = Eps / 100.0;
            double x = b;
            double Dx;

            double f2p(double x, double D)
            {
                return (f(x + D) + f(x - D) - 2 * f(x)) / (D * D);
            }

            double fp(double x, double D)
            {
                return (f(x + D) - f(x - D)) / (2 * D);
            }

            if (f(x) * f2p(x, D) < 0)
                x = a;

            if (f(x) * f2p(x, D) <= 0)
            {
                Console.WriteLine("Для заданого рівняння збіжність методу Ньютона не гарантується.");
                Console.ReadLine();
                return double.NaN;
            }

            Console.WriteLine("\nОбчислення кореня методом Ньютона:\n");

            for (int i = 1; i <= Kmax; i++)
            {
                Dx = f(x) / fp(x, D);
                x = x - Dx;
                Console.WriteLine($"Ітерація {i}: x = {x:F10}, Dx = {Dx:E}");

                if (Math.Abs(Dx) < Eps)
                {
                    Console.WriteLine($"\nЗнайдено корінь: x = {x:F10}");
                    Console.WriteLine($"Кількість ітерацій: {i}");
                    Console.ReadLine();
                    return x;
                }
            }

            Console.WriteLine($"\n За {Kmax} ітерацій корінь із точністю {Eps} не знайдено.");
            Console.ReadLine();
            return double.NaN;
        }

        static double BisectionMethod(double a, double b, double Eps, int Kmax)
        {
            Console.Write("Бажаєте виконати табуляцію перед методом? (y/n): ");
            string ans = Console.ReadLine().ToLower();

            if (ans == "y" || ans == "т")
            {
                Console.Write("Введіть крок табуляції: ");
                double step = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("\nТабуляція функції f(x) = x² - 4");
                Console.WriteLine("------------------------------------------------------------");
                Console.WriteLine($"{"x",10} {"f(x)",15} {"Оцінка кореня",20}");
                Console.WriteLine("------------------------------------------------------------");

                double prevX = a;
                double prevF = f(prevX);
                Console.WriteLine($"{prevX,10:F3} {prevF,15:F6}");

                for (double x = a + step; x <= b; x += step)
                {
                    double fx = f(x);
                    Console.WriteLine($"{x,10:F3} {fx,15:F6}");

                    if (prevF * fx < 0)
                    {
                        double approxRoot = (prevX + x) / 2.0;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"*** Між x = {prevX:F3} і x = {x:F3} знаходиться корінь!");
                        Console.WriteLine($"≈ Приблизно x = {approxRoot:F6}, f(x) = {f(approxRoot):F6} ***");
                        Console.ResetColor();
                    }

                    prevX = x;
                    prevF = fx;
                }

                Console.WriteLine("------------------------------------------------------------");
                Console.WriteLine("Табуляцію завершено.\n");
            }

            int Lich = 0;
            double c;

            if (f(a) * f(b) > 0)
            {
                Console.WriteLine(" На інтервалі [a, b] немає зміни знаку функції (f(a)*f(b) > 0).");
                Console.ReadLine();
                return double.NaN;
            }

            Console.WriteLine("\nОбчислення кореня методом ділення навпіл:\n");

            while (Math.Abs(b - a) > Eps && Lich < Kmax)
            {
                Lich++;
                c = 0.5 * (a + b);

                Console.WriteLine($"Ітерація {Lich}: a = {a:F6}, b = {b:F6}, c = {c:F6}, f(c) = {f(c):F6}");

                if (Math.Abs(f(c)) < Eps)
                {
                    Console.WriteLine($"\n Знайдено корінь: x = {c:F10}");
                    Console.WriteLine($"Кількість ітерацій: {Lich}");
                    Console.ReadLine();
                    return c;
                }
                else if (f(a) * f(c) < 0)
                    b = c;
                else
                    a = c;
            }

            if (Lich >= Kmax)
            {
                Console.WriteLine($"\n За {Kmax} ітерацій корінь із заданою точністю {Eps} не знайдено.");
            }
            else
            {
                double root = (a + b) / 2.0;
                Console.WriteLine($"\n Знайдено корінь: x = {root:F10}");
                Console.WriteLine($"Кількість ітерацій: {Lich}");
            }

            Console.ReadLine();
            return (a + b) / 2;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Лабораторна робота №4 — Шаравара");
            Console.WriteLine("Методи:");
            Console.WriteLine("1 — Ділення навпіл (з опцією табуляції)");
            Console.WriteLine("2 — Ньютон");
            Console.Write("Оберіть варіант (1 або 2): ");
            int choice = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введіть ліву межу a: ");
            double A = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введіть праву межу b: ");
            double B = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введіть точність Eps: ");
            double Eps = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введіть максимальну кількість ітерацій Kmax: ");
            int Kmax = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
                BisectionMethod(A, B, Eps, Kmax);
            else if (choice == 2)
                NewtonMethod(A, B, Eps, Kmax);
            else
                Console.WriteLine("Невірний вибір методу.");

            Console.ReadLine();
        }
    }
}

