// Гномья сортировка. Сортировка вставками (от большего к меньшему).

// ОСТАЛОСЬ 3 ЛАБА ТЕОРИЯ СЛАБАЯ ЗАДАЧА И СИЛЬНАЯ ЗАДАЧА 4 ЛАБА
using System.Diagnostics;
//

class Program
{
    //
    static double IsATrullyCorrect()
    {
        double a = 0;
        bool isCorrectA = false;
        bool isSuitableA = false;

        while (isCorrectA == false || isSuitableA == false)
        {
            Console.Write("Введите число для a: ");
            string inputA = Console.ReadLine();
            isCorrectA = double.TryParse(inputA, out a);

            if (isCorrectA == false)
            {
                Console.WriteLine("Пожалуйста, введите число.");
                continue; //-чтобы перешел к следующей проверке
            }
            double cos = Math.Cos(2 * (a * Math.PI / 180));
            isSuitableA = cos > 0.000001; //-должна быть переменная, а не пример, не знаю почему
            if (isSuitableA == false)
            {
                Console.WriteLine("Косинус не может быть отрицательным или равным 0. Пожалуйста, введите введите верное значение.");
            }
        }
        return a;
    }
    //
    static double IsBTrullyCorrect()
    {
        double b = 0;
        bool isCorrectB = false;
        bool isSuitableB = false;
        while (isCorrectB == false || isSuitableB == false)
        {
            Console.Write("Введите число для b: ");
            string inputB = Console.ReadLine();
            isCorrectB = double.TryParse(inputB, out b);
            if (isCorrectB == false)
            {
                Console.WriteLine("Пожалуйста, введите число.");
                continue;
            }
            isSuitableB = b > 1;
            if (isSuitableB == false) { Console.WriteLine("Аргумент логарифма не может быть отрицательным или равным 0 или 1. Пожалуйста, введите введите верное значение."); }

        }
        return b;
    }
    //
    static int IsZTrullyCorrect()
    {
        int z = 0;
        bool isCorrectZ = false;
        bool isSuitableZ = false;
        while (isCorrectZ == false || isSuitableZ == false)
        {
            Console.Write("Введите размер массива: ");
            string inputA = Console.ReadLine();
            isCorrectZ = int.TryParse(inputA, out z);
            if (isCorrectZ == false)
            {
                Console.WriteLine("Пожалуйста, введите число.");
                continue;
            }
            bool rightA = (z > 0);
            isSuitableZ = rightA;
            if (isSuitableZ == false)
            {
                Console.WriteLine("Массив должен быть положительным");
            }
        }
        return z;
    }
    //
    static double MathProblem(double x, double y)
    {
        double radian = x * Math.PI / 180;
        double cosDown = Math.Cos(2 * radian);
        double down = Math.Sqrt(cosDown);
        double up = Math.Log(y, 5);
        double sin = Math.Sin(up / down);
        double y1 = sin * sin;
        double answer = Math.Round(y1, 4);
        return answer;
    }
    //
    static void GuessAnswer(double correctAnswer)
    {
        int attempts = 3;
        bool isGame = true;
        double yourAnswer = 0;
        while (isGame == true && attempts > 0)
        {
            bool isItNumber = false; // все, что связано с проверками, внутри цикла
            while (isItNumber == false)
            {
                Console.Write("Какое решение уравнения?");
                string inputYou = Console.ReadLine();
                isItNumber = double.TryParse(inputYou, out yourAnswer);
                if (isItNumber == false) { Console.WriteLine("Пожалуйста, введите число."); }
            }
            if (yourAnswer == correctAnswer)
            {
                Console.WriteLine("Верно! Ответ действительно: " + correctAnswer);

                return;
            }
            else
            {
                attempts--;// как -1
                if (attempts > 0) { Console.WriteLine($"Неверно. У вас осталось: {attempts} попыток"); }
                else
                {
                    Console.WriteLine("Вы продули!");
                    Console.WriteLine($"Правильный ответ был: {correctAnswer}");
                }
            }
        }
    }
    //
    static int[] MassiveB(int z)
    {
        int[] b = new int[z];
        for (int i = 0; i < z; i++) { b[i] = Random.Shared.Next(1, 101); }
        return b;
    }
    static void MassiveBPrint(int[] bi)
    {
        if (bi.Length > 10)
        {
            Console.WriteLine("Длина массива слишком большая, выводить не буду");
            return;
        }
        Console.WriteLine(string.Join(", ", bi)); 
    }
    //
    static int[] M4551V3_B(int[] b)
    {
        int[] stillLifeB = new int[b.Length];
        Array.Copy(b, stillLifeB, b.Length);
        return stillLifeB;
    }
    //
    static int[] InsertionSort(int[] bi)
    {
        for (int i = 1; i < bi.Length; i++)
        {
            int pieceB = bi[i]; // - сохранение элемента
            int j = i - 1; //- самый 1 элемент
            while (j >= 0 && bi[j] < pieceB)
            {
                bi[j + 1] = bi[j]; //- правое становится левым
                j --; // - шаг назад
            }
            bi[j + 1] = pieceB; // - выполняется, если не сработал while (достаем, что сохранили из горшочка)
        }
        return bi;
    }
    //
    static int[] GnomeSort(int[] bi)
    {
        int gnomeStep = 0;

        while (gnomeStep < bi.Length)
        {
            if (gnomeStep == 0) // - начало
            {
                gnomeStep++;
            }
            else if (bi[gnomeStep] <= bi[gnomeStep - 1]) // - если 1 меньше 2
            {
                gnomeStep++;
            }

            else // - если 1 больше 2
            {
                int savePot = bi[gnomeStep]; // сохранить число
                bi[gnomeStep] = bi[gnomeStep - 1];
                bi[gnomeStep - 1] = savePot; // меняем местами

                gnomeStep--;
            }
        }
        return bi;
    }
    //
    static void AnnouncementOfResultsInsertion(int[] bi, string name)
    {
        Stopwatch stopwatch = new Stopwatch();

        stopwatch.Start();
        InsertionSort(bi);
        stopwatch.Stop();

        // Использование Ticks (тактов) или общего времени позволит увидеть микроскопическую разницу.
        long timeEnd = stopwatch.ElapsedMilliseconds;

        Console.Write($"Вставки({name}): ");

        // Выводим время в тактах процессора (или можно использовать stopwatch.Elapsed.TotalMicroseconds)
        Console.WriteLine(" - Время выполнения: " + timeEnd);
    }
    //
    static void AnnouncementOfResultsGnome(int[] bi, string name)
    {
        Stopwatch stopwatch = new Stopwatch();

        stopwatch.Start();
        GnomeSort(bi);
        stopwatch.Stop();

        long timeEnd = stopwatch.ElapsedMilliseconds;

        Console.Write($"Гном({name}): ");

        Console.WriteLine(" - Время выполнения: " + timeEnd);
    }
    //
    static void SayMyName()
    {
        Console.WriteLine("       //         //         //    //    //  //      ///  //      //");
        Console.WriteLine("      ///        ///        //    //    //  //     ////  //      //");
        Console.WriteLine("     ////       ////       //    //    //  //    // //  //      //");
        Console.WriteLine("    // //      /////      //    //    //  //   //  //  //      //");
        Console.WriteLine("   //  //     //  //     //    //    //  //  //   //  //////////");
        Console.WriteLine("  //   //    ///////    //    //    //  // //    //  //      //");
        Console.WriteLine(" //    //   //    //   //    //    //  ////     //  //      //");
        Console.WriteLine("//     //  //     //  //////////////  ///      //  //      //");
        Console.WriteLine("                                                                                ");
        Console.WriteLine("       //         ////////  ///////////     //    //      ////      ///");
        Console.WriteLine("      ///        //      //     //                       // //     // \\");
        Console.WriteLine("     ////       //      //     //        ////////////   //  //    //   \\");
        Console.WriteLine("    /////      //      //     //        //             //   //   //     \\");
        Console.WriteLine("   //  //     /////////      //        ////////////   //    //  //       \\");
        Console.WriteLine("  ///////    //             //        //             //     // //         \\");
        Console.WriteLine(" //    //   //             //        //             //      ////           \\");
        Console.WriteLine("//     //  //             //        ////////////   //       ///             \\");
        Console.WriteLine("Павлович 6103-090301D");
    }
    //
    static bool AreYouLeavingMe()
    {
        string buff2 = null;
        do
        {
            Console.WriteLine("Вы уверены, что хотите выйти? (д/н)");
            buff2 = Console.ReadLine();
            switch (buff2)
            {
                case "д":
                    return true;
                case "н":
                    return false;
            }

        }
        while (buff2 != "д");
        return false;
    }
    //
    static void Case1()
    {
        Console.WriteLine("Пример: у = sin^2(log5(b)/sqrt(cos(2a))");
        double a = IsATrullyCorrect();
        double b = IsBTrullyCorrect();
        double correctAnswer = MathProblem(a, b);
        GuessAnswer(correctAnswer);
    }
    //
    static void Case3()
    {
        int z = IsZTrullyCorrect();
        int[] b = MassiveB(z);

        int[] forInsertion = M4551V3_B(b);
        int[] forGnome = M4551V3_B(b);

        Console.WriteLine("Исходный массив:");
        MassiveBPrint(b);
        Console.WriteLine();

        // Сортировка вставками
        AnnouncementOfResultsInsertion(forInsertion, "original");
        Console.WriteLine("Вставками:");
        MassiveBPrint(forInsertion);
        Console.WriteLine();

        // Сортировка гномом
        AnnouncementOfResultsGnome(forGnome, "0r1g1n4l");
        Console.WriteLine("Гномом:");
        MassiveBPrint(forGnome);
        Console.WriteLine();
    }
    //
    static void Main(string[] args)
    {
        Console.CursorVisible = false;
        string[] menuItems = { "Отгадай ответ", "Об авторе", "Сортировка массива", "Выход" };
        int selectedIndex = 0;
        bool keepRunning = true;

        // Главный цикл меню
        while (keepRunning)
        {
            Console.Clear();
            Console.WriteLine("=== ГЛАВНОЕ МЕНЮ ===");
            Console.WriteLine("Управление: Стрелки Вверх/Вниз, Выбор: Enter\n");

            // Отрисовка пунктов меню
            for (int i = 0; i < menuItems.Length; i++)
            {
                if (i == selectedIndex)
                {
                    // Подсветка
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.WriteLine($"> {menuItems[i]} <");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"  {menuItems[i]}  ");
                }
            }

            // Ожидание нажатия клавиши
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            // Обработка нажатий 
            switch (keyInfo.Key)
            {
                case ConsoleKey.UpArrow:
                    selectedIndex--;
                    if (selectedIndex < 0) selectedIndex = menuItems.Length - 1; // вверх
                    break;

                case ConsoleKey.DownArrow:
                    selectedIndex++;
                    if (selectedIndex >= menuItems.Length) selectedIndex = 0; // вниз
                    break;

                case ConsoleKey.Enter:
                    Console.Clear();
                    Console.CursorVisible = true;

                    // Вызываем метод обработки. Если метод вернул false — выходим из цикла
                    keepRunning = HandleSelect(selectedIndex);

                    if (keepRunning)
                    {
                        Console.WriteLine("\nНажмите любую клавишу, чтобы вернуться в главное меню...");
                        Console.ReadKey(true);
                    }
                    Console.CursorVisible = false;
                    break;
            }
        }
    }

    // Метод обработки выбора (теперь вызывает ваши основные методы)
    static bool HandleSelect(int index)
    {
        switch (index)
        {
            case 0:
                Case1();
                break;

            case 1:
                SayMyName();
                break;

            case 2:
                Case3();
                break;

            case 3:
                if (AreYouLeavingMe())
                {
                    Console.WriteLine("Выход из программы...");
                    return false; // Завершает цикл в Main
                }
                break;
        }
        return true; // Продолжает цикл и возвращает в меню
    }

}

// long timeMs = stopwatch.ElapsedMilliseconds;
// long tineEnd = stopwatch.ElapsedTicks;