namespace DzPolimorf2
{
    class Program
    {
        static void Main()
        {
            // №1
            var a1 = new Abiturient("Иван Иваныч", 4.6, 5, "01.07");
            var a2 = new Abiturient("Петр Петрович", 4.6, 3, "02.07");

            Console.WriteLine(a1.Info());
            Console.WriteLine(a2.Info());

            Console.WriteLine($"a1 > a2: {a1 > a2}");
            Console.WriteLine($"a1 < a2: {a1 < a2}");

            Console.WriteLine($"Зачислен: {Postuplenie.Check(a1)}");

            Console.WriteLine();

            // №2
            var v = new Vklad("Плательщик", 1000);
            var c = new Credit("Плательщик", 300);

            Console.WriteLine(v.Info());
            Console.WriteLine(c.Info());

            v++;
            Console.WriteLine($"После процента: {v.Info()}");

            var result = v - c;
            Console.WriteLine($"После вычета кредита: {result.Info()}");

            Console.WriteLine();

            // №3
            Console.Write("Введите количество строк: ");
            int rows = int.Parse(Console.ReadLine());

            Console.Write("Введите количество столбцов: ");
            int cols = int.Parse(Console.ReadLine());

            Matrix m1 = new Matrix(rows, cols);
            Matrix m2 = new Matrix(rows, cols);

            Console.WriteLine("Заполнение первой матрицы:");
            FillMatrix(m1, rows, cols);

            Console.WriteLine("Заполнение второй матрицы:");
            FillMatrix(m2, rows, cols);

            Console.WriteLine("Матрица 1:");
            m1.Print();

            Console.WriteLine("Матрица 2:");
            m2.Print();

            Matrix sum = m1 + m2;
            Matrix diff = m1 - m2;
            Matrix mulNum = m1 * 2;

            Console.WriteLine("Сумма:");
            sum.Print();

            Console.WriteLine("Разность:");
            diff.Print();

            Console.WriteLine("Умножение на число:");
            mulNum.Print();

            Console.WriteLine($"m1 > m2: {m1 > m2}");
            Console.WriteLine($"m1 < m2: {m1 < m2}");
        }

        static void FillMatrix(Matrix m, int rows, int cols)
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"[{i},{j}] = ");
                    m[i, j] = int.Parse(Console.ReadLine());
                }
            }
        }
    }
}
