using System.Text;

namespace Less1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            //Task1();
            //Task2();
            //Task3();
            Task4();
        }

        public static void Task1()
        {
            Console.WriteLine("It's easy to win forgiveness for being wrong;\nbeing right is what gets you into real trouble.\nBjarne Stroustrup");
        }

        public static void Task2()
        {
            int[] array = new int[5];
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Введіть {i + 1} число: ");
                string s = Console.ReadLine();
                if (!int.TryParse(s, out array[i])) {
                    Console.WriteLine("Це не число");
                    return;
                }
            }
            int mult = 1;
            for (int i = 0; i < array.Length; i++)
            {
                mult *= array[i];
            }
            Console.WriteLine($"Найменше число: {array.Min()}. Найбільше число: {array.Max()}. Сума чисел: {array.Sum()}. Добуток чисел: {mult}.");
        }
        public static void FlipSixDigitNumber(ref string s, out int number)
        {
            if (!int.TryParse(s, out number))
            {
                number = -1;
                s = "Це не число";
            }
            if (s.Length != 6)
            {
                number = -2;
                s = "Число має складатися з 6 цифр";
            }
            char[] arrChar = s.ToCharArray();
            Array.Reverse(arrChar);
            s = new string(arrChar);
        }

        public static void Task3()
        {
            int a;
            string s;
            Console.Write("Введіть 6-цифрове число: ");
            do
            {
                s = Console.ReadLine();
                if (int.TryParse(s, out a))
                {
                    Console.WriteLine($"number = {a}");
                    FlipSixDigitNumber(ref s, out a);
                    Console.WriteLine($"number = {s} : {a}");
                    break;
                }
            } while (true);
        }

        public static void Task4()
        {
            int lower, upper;
            Console.Write("Введіть верхню межу діапазону: ");
            string u = Console.ReadLine();
            if (!int.TryParse(u, out upper))
            {
                Console.WriteLine("Це не число");
                return;
            }
            Console.Write("Введіть нижню межу діапазону: ");
            string l = Console.ReadLine();
            if (!int.TryParse(l, out lower))
            {
                Console.WriteLine("Це не число");
                return;
            }
            if (lower > upper)
            {
                int temp = lower;
                lower = upper;
                upper = temp;
            }

            Console.Write("Числа Фібоначчі: ");
            for (int i = lower; i < upper; i++)
            {
                if (i == (i - 1) + (i - 2))
                {
                    Console.Write(i + " ");
                }
            }
            Console.WriteLine();
        }
    }
}
