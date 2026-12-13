using System;
using System.Globalization;

class Программа
{
    const double Погрешность = 1e-9;

    static bool СтолбецНулевой(double[,] матрица, int номерСтолбца)
    {
        int строк = матрица.GetLength(0);
        for (int i = 0; i < строк; i++)
            if (Math.Abs(матрица[i, номерСтолбца]) > Погрешность)
                return false;
        return true;
    }
    static bool СтрокаУбывает(double[,] матрица, int номерСтроки)
    {
        int столбцов = матрица.GetLength(1);
        for (int j = 0; j < столбцов - 1; j++)
            if (матрица[номерСтроки, j] < матрица[номерСтроки, j + 1])
                return false;
        return true;
    }
    static bool СтрокаСимметрична(double[,] матрица, int номерСтроки)
    {
        int столбцов = матрица.GetLength(1);
        for (int j = 0; j < столбцов / 2; j++)
            if (Math.Abs(матрица[номерСтроки, j] - матрица[номерСтроки, столбцов - 1 - j]) > Погрешность)
                return false;
        return true;
    }
    static bool[] ПолучитьВектор(double[,] матрица)
    {
        int строк = матрица.GetLength(0);
        int столбцов = матрица.GetLength(1);
        int размер = Math.Min(строк, столбцов);
        bool[] вектор = new bool[размер];

        for (int k = 0; k < размер; k++)
        {
            вектор[k] = СтолбецНулевой(матрица, k)
                     && СтрокаУбывает(матрица, k)
                     && СтрокаСимметрична(матрица, k);
        }
        return вектор;
    }
    static int ПрочитатьЦелое(string подсказка, int минимум, int максимум)
    {
        while (true)
        {
            Console.Write(подсказка);
            string ввод = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(ввод))
            {
                Console.WriteLine("Пустой ввод, введите целое число.");
                continue;
            }
            if (!int.TryParse(ввод, out int число))
            {
                Console.WriteLine("Это не целое число, попробуйте ещё раз.");
                continue;
            }
            if (число < минимум || число > максимум)
            {
                Console.WriteLine($"Число должно быть от {минимум} до {максимум}.");
                continue;
            }
            return число;
        }
    }
    static double[,] ПрочитатьМатрицу(int строк, int столбцов)
    {
        double[,] матрица = new double[строк, столбцов];
        Console.WriteLine($"Введите матрицу по строкам ({столбцов} чисел через пробел):");

        for (int i = 0; i < строк; i++)
        {
            while (true)
            {
                Console.Write($"Строка {i + 1}: ");
                string строкаВвода = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(строкаВвода))
                {
                    Console.WriteLine($"Строка пустая. Нужно {столбцов} чисел.");
                    continue;
                }

                string[] части = строкаВвода.Split(
                    new[] { ' ', '\t' },
                    StringSplitOptions.RemoveEmptyEntries);

                if (части.Length != столбцов)
                {
                    Console.WriteLine($"Введено {части.Length} чисел, а нужно {столбцов}.");
                    continue;
                }

                bool всеЧислаВерные = true;
                for (int j = 0; j < столбцов; j++)
                {
                    if (!double.TryParse(части[j], NumberStyles.Float,
                            CultureInfo.InvariantCulture, out double число))
                    {
                        Console.WriteLine($"«{части[j]}» — не число, повторите ввод строки.");
                        всеЧислаВерные = false;
                        break;
                    }
                    матрица[i, j] = число;
                }
                if (всеЧислаВерные) break;
            }
        }
        return матрица;
    }

    static void Main()
    {
        int строк = ПрочитатьЦелое("Введите n (строки, от 1 до 100): ", 1, 100);
        int столбцов = ПрочитатьЦелое("Введите m (столбцы, от 1 до 100): ", 1, 100);

        double[,] матрица = ПрочитатьМатрицу(строк, столбцов);

        Console.WriteLine("\nИсходная матрица:");
        for (int i = 0; i < строк; i++)
        {
            for (int j = 0; j < столбцов; j++)
                Console.Write(матрица[i, j] + "\t");
            Console.WriteLine();
        }

        bool[] вектор = ПолучитьВектор(матрица);

        Console.WriteLine("\nЛогический вектор:");
        for (int k = 0; k < вектор.Length; k++)
            Console.WriteLine($"k = {k}: {вектор[k]}");

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}






