using System;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            
      
            Console.WriteLine("\nВыберите действие:");
            Console.WriteLine("1 - Перевод в двоичную систему счисления");
            Console.WriteLine("2 - Перевод в восьмеричную систему счисления");
            Console.WriteLine("3 - Перевод в десятичную систему счисления");
            Console.WriteLine("4 - Выход");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();

            if (choice == "4")
            {
               
                break;
            }

            if (choice != "1" && choice != "2" && choice != "3")
            {
                Console.WriteLine("Неверный выбор. Пожалуйста, выберите 1, 2, 3 или 4.");
                continue;
            }

            Console.Write("Введите число: ");
            string input = Console.ReadLine();

            try
            {
                if (choice == "1")
                {
                    //тут в двоинчую
                    long number = long.Parse(input);
                    string binary = Convert.ToString(number, 2);
                    Console.WriteLine($"Число {number} в двоичной системе: {binary}");

                    Console.WriteLine("\nДополнительные действия:");
                    Console.WriteLine("1 - Перевести в восьмеричную систему");
                    Console.WriteLine("2 - Выход в главное меню");
                    Console.Write("Ваш выбор: ");

                    string subChoice = Console.ReadLine();
                    if (subChoice == "1")
                    {
                        string octal = Convert.ToString(number, 8);
                        Console.WriteLine($"Число {number} в восьмеричной системе: {octal}");
                    }
                    else if (subChoice != "2")
                    {
                        Console.WriteLine("Неверный выбор. Возвращение в главное меню.");
                    }
                }
                else if (choice == "2")
                {
                    // В восьмеричную
                    long number = long.Parse(input);
                    string octal = Convert.ToString(number, 8);
                    Console.WriteLine($"Число {number} в восьмеричной системе: {octal}");

                    Console.WriteLine("\nДополнительные действия:");
                    Console.WriteLine("1 - Перевести в двоичную систему");
                    Console.WriteLine("2 - Выход в главное меню");
                    Console.Write("Ваш выбор: ");

                    string subChoice = Console.ReadLine();
                    if (subChoice == "1")
                    {
                        string binary = Convert.ToString(number, 2);
                        Console.WriteLine($"Число {number} в двоичной системе: {binary}");
                    }
                    else 
                    {
                        Console.WriteLine("Возвращение в главное меню");
                    }
                }
                else if (choice == "3")
                {
                    // Перевод в десятичную систему
                    Console.Write("Выберите систему счисления исходного числа (2 - двоичная, 8 - восьмеричная): ");
                    string baseChoice = Console.ReadLine();

                    long decimalNumber;
                    if (baseChoice == "2")
                    {
                        decimalNumber = Convert.ToInt64(input, 2);
                        Console.WriteLine($"Число {input} (двоичное) в десятичной системе: {decimalNumber}");
                    }
                    else if (baseChoice == "8")
                    {
                        decimalNumber = Convert.ToInt64(input, 8);
                        Console.WriteLine($"Число {input} (восьмеричное) в десятичной системе: {decimalNumber}");
                    }
                    else
                    {
                        Console.WriteLine("Возвращение в главное меню.");
                        continue;
                    }

                    Console.WriteLine("\nДополнительные действия:");
                    Console.WriteLine("1 - Перевести СРАЗУ в другую систему (2 - двоичная, 8 - восьмеричная)");
                    Console.WriteLine("2 - В меню");
                    Console.Write("Выбрать: ");

                    string subChoice = Console.ReadLine();
                    if (subChoice == "1")
                    {
                        Console.Write("Нужная система счисления (2 - двоичная, 8 - восьмеричная): ");
                        string targetBase = Console.ReadLine();
                        if (targetBase == "2")
                        {
                            string binary = Convert.ToString(decimalNumber, 2);
                            Console.WriteLine($"Число {decimalNumber} в двоичной системе: {binary}");
                        }
                        else if (targetBase == "8")
                        {
                            string octal = Convert.ToString(decimalNumber, 8);
                            Console.WriteLine($"Число {decimalNumber} в восьмеричной системе: {octal}");
                        }
                        else
                        {
                            Console.WriteLine("Возвращение в главное меню.");
                        }
                    }
                    else if (subChoice != "2")
                    {
                        Console.WriteLine("Возвращение в главное меню.");
                    }
                }
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (OverflowException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            
        }
    }
}