using System;

namespace lab42
{
    class Program
    {
        static double f(double x, ref int k1)
        {
            switch (k1)
            {
                case 0: return x * x - 4;
                case 1: return 3 * x - 4 * Math.Log(x) - 5;
                case 2: return x * x * x - 6 * x + 2;
            }
            return 0;
        }

        static double fp(double x, double d, ref int k1)
        {
            return (f(x + d, ref k1) - f(x, ref k1)) / d;
        }

        static double f2p(double x, double d, ref int k1)
        {
            return (f(x + d, ref k1) + f(x - d, ref k1) - 2 * f(x, ref k1)) / (d * d);
        }

       
        static double MDP(double a, double b, double Eps, ref int k1, ref int L)
        {
            double c = 0, Fc;
            L = 0;

            while (b - a > Eps)
            {
                c = 0.5 * (b - a) + a;
                L++;
                Fc = f(c, ref k1);
                if (Math.Abs(Fc) < Eps) return c;
                if (f(a, ref k1) * Fc > 0) a = c;
                else b = c;
            }
            return c;
        }

     
        static double MN(double a, double b, double Eps, ref int k1, int Kmax, ref int L)
        {
            double x, Dx, D;
            int i;
            Dx = 0.0;
            D = Eps / 100.0;
            x = b;
            L = 0;

            if (f(x, ref k1) * f2p(x, D, ref k1) < 0) x = a;
            if (f(x, ref k1) * f2p(x, D, ref k1) < 0)
                Console.WriteLine("Для цього рівняння збіжність ітерацій не гарантована");

            
            for (i = 1; i <= Kmax; i++)
            {
                Dx = f(x, ref k1) / fp(x, D, ref k1);
                x = x - Dx;
                if (Math.Abs(Dx) < Eps)
                {
                    L = i;
                    return x;
                }
            }

            Console.WriteLine("За задану кількість ітерацій кореня не знайдено");
            return -1000.0;
        }

        static void Main(string[] args)
        {
            try
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;//шоб укр. писати можна було(була буква "І")


                Console.WriteLine("Розв'язання нелінійних рівнянь");
                Console.WriteLine("Оберіть рівняння:");
                Console.WriteLine("0: x² - 4 = 0");
                Console.WriteLine("1: 3x - 4·ln(x) - 5 = 0");
                Console.WriteLine("2: x³ - 6x + 2 = 0");
                Console.Write("Ваш вибір (0, 1 або 2): ");
                int equationChoice = Convert.ToInt32(Console.ReadLine());

                Console.Write("Введіть ліву межу інтервалу a: ");
                double a = Convert.ToDouble(Console.ReadLine());

                Console.Write("Введіть праву межу інтервалу b: ");
                double b = Convert.ToDouble(Console.ReadLine());

                Console.Write("Введіть точність Eps: ");
                double eps = Convert.ToDouble(Console.ReadLine());




       
                Console.WriteLine();
                Console.WriteLine("Оберіть метод розв'язання:");
                Console.WriteLine("1 - Метод ділення навпіл");
                Console.WriteLine("2 - Метод Ньютона");
                Console.Write("Ваш вибір (1 або 2): ");

                int methodChoice = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                double root;
                int iterations = 0;
                int equationType = equationChoice;

                switch (methodChoice)
                {
                    case 1:
                      
                        root = MDP(a, b, eps, ref equationType, ref iterations);
                        Console.WriteLine("Результати методу ділення навпіл:");
                        Console.WriteLine($"Знайдений корінь: x = {root:F10}");
                        Console.WriteLine($"Кількість поділів: {iterations}");
                        break;

                    case 2:
                       
                        Console.Write("Введіть максимальну кількість ітерацій: ");
                        int maxIterations = Convert.ToInt32(Console.ReadLine());

                        root = MN(a, b, eps, ref equationType, maxIterations, ref iterations);
                        if (root != -1000.0)
                        {
                            Console.WriteLine("Результати методу Ньютона:");
                            Console.WriteLine($"Знайдений корінь: x = {root:F10}");
                            Console.WriteLine($"Кількість ітерацій: {iterations}");
                        }
                        break;

                    default:
                        Console.WriteLine("Невірний вибір методу!");
                        break;
                }
            }

            

            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Console.WriteLine();
            Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}