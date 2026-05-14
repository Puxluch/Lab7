using System;
using Lab7;

namespace Lab7_App
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            List list = new List();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\nПрограма");
                Console.WriteLine("1 - Додати елемент");
                Console.WriteLine("2 - Видалити елемент за індексом");
                Console.WriteLine("3 - Вивести список на екран (foreach)");
                Console.WriteLine("4 - Знайти перше значення більше за задане в 2 рази");
                Console.WriteLine("5 - Знайти кількість елементів, більших за 3.14 (або інше)");
                Console.WriteLine("6 - Отримати новий список з елементів більших за задане значення");
                Console.WriteLine("7 - Видалити елементи, які більші за середнє значення");
                Console.WriteLine("8 - Отримати елемент за індексом");
                Console.WriteLine("0 - Вийти");
                Console.Write("Оберіть дію: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("введіть число (float): ");
                        if (float.TryParse(Console.ReadLine(), out float v))
                        {
                            list.Add(v);
                        }
                        else
                        {
                            Console.WriteLine("невірний формат числа");
                        }
                            break;

                    case "2":
                        Console.Write("введіть індекс: ");
                        if (int.TryParse(Console.ReadLine(), out int delIdx))
                        {
                            if (delIdx >= 0 && delIdx < list.Count)
                            {
                                list.RemoveAt(delIdx);
                                Console.WriteLine("елемент видалено");
                            }
                            else
                            {
                                Console.WriteLine("індекс поза межами списку");
                            }
                        }
                        break;

                    case "3":
                        Console.Write("список: ");
                        foreach (var x in list)
                        {
                            Console.Write($"{x} ");
                        }
                            Console.WriteLine($"\nКількість елементів: {list.Count}");
                        break;

                    case "4":
                        Console.Write("введіть X: ");
                        if (float.TryParse(Console.ReadLine(), out float xVal))
                        {
                            if (list.FindFirstGreaterThanTwice(xVal, out float res))
                            {
                                Console.WriteLine($"знайдено перше значення: {res}");
                            }
                            else
                            { 
                                Console.WriteLine("таких значень не знайдено"); 
                            }
                        }
                        break;

                    case "5":
                        Console.Write("введіть поріг (3,14): ");
                        if (float.TryParse(Console.ReadLine(), out float p1))
                        {
                            Console.WriteLine($"Кількість елементів: {list.CountGreaterThan(p1)}");
                        }
                        break;

                    case "6":
                        Console.Write("поріг для нового списку: ");
                        if (float.TryParse(Console.ReadLine(), out float p2))
                        {
                            var newList = list.GetNewListGreater(p2);
                            Console.Write("Новий список: ");
                            foreach (var item in newList) Console.Write($"{item} ");
                            Console.WriteLine();
                        }
                        break;

                    case "7":
                        if (list.Count > 0)
                        {
                            list.RemoveAboveAverage();
                            Console.WriteLine("видалено елементи вище середнього");
                        }
                        else 
                        {
                            Console.WriteLine("список порожній"); 
                        }
                        break;

                    case "8":
                        Console.Write("введіть індекс: ");
                        if (int.TryParse(Console.ReadLine(), out int getIdx))
                        {
                            if (getIdx >= 0 && getIdx < list.Count)
                            {
                                Console.WriteLine($"значення під індексом {getIdx}: {list[getIdx]}");
                            }
                            else
                            {
                                Console.WriteLine("невірний індекс");
                            }
                            }
                            break;

                    case "0":
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("невірна команда");
                        break;
                }
            }
        }
    }
}