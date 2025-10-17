using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        bool continueCalculations = true;
        List<string> history = new List<string>();

        while (continueCalculations)
        {
            Console.Write("Введите первое число: ");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите второе число: ");
            int num2 = Convert.ToInt32(Console.ReadLine());

            bool sameNumbers = true;

            while (sameNumbers)
            {
                Console.WriteLine("\nВыберите операцию:");
                Console.WriteLine("1. Сложение");
                Console.WriteLine("2. Вычитание");
                Console.WriteLine("3. Умножение");
                Console.WriteLine("4. Деление");
                Console.WriteLine("5. Выход");
                Console.WriteLine("6. Показать историю операций");

                Console.Write("Ваш выбор: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                int result = 0;
                string operation = "";
                bool operationPerformed = true;

                switch (choice)
                {
                    case 1:
                        result = num1 + num2;
                        operation = "+";
                        Console.WriteLine($"Результат: {num1} {operation} {num2} = {result}");
                        break;
                    case 2:
                        result = num1 - num2;
                        operation = "-";
                        Console.WriteLine($"Результат: {num1} {operation} {num2} = {result}");
                        break;
                    case 3:
                        result = num1 * num2;
                        operation = "*";
                        Console.WriteLine($"Результат: {num1} {operation} {num2} = {result}");
                        break;
                    case 4:
                        if (num2 != 0)
                        {
                            result = num1 / num2;
                            operation = "/";
                            Console.WriteLine($"Результат: {num1} {operation} {num2} = {result}");
                        }
                        else
                        {
                            Console.WriteLine("Ошибка: деление на ноль!");
                            operationPerformed = false;
                        }
                        break;
                    case 5:
                        sameNumbers = false;
                        continueCalculations = false;
                        Console.WriteLine("Выход из программы...");
                        break;
                    case 6:
                        ShowHistory(history);
                        operationPerformed = false;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор операции. Попробуйте снова.");
                        operationPerformed = false;
                        break;
                }

                if (operationPerformed && choice >= 1 && choice <= 4)
                {
                    // Добавляем операцию в историю
                    string historyEntry = $"{num1}{operation}{num2}={result}";
                    history.Add(historyEntry);

                    // Ограничиваем историю последними 5 операциями
                    if (history.Count > 5)
                    {
                        history.RemoveAt(0);
                    }
                }
            }
        }
    }

    static void ShowHistory(List<string> history)
    {
        if (history.Count == 0)

     
{
            Console.WriteLine("История операций пуста.");
            return;
        }

        Console.WriteLine("\nИстория последних операций:");
        foreach (string operation in history)
        {
            Console.WriteLine(operation);
        }
    }
}