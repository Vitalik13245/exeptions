using System;
using System.Collections.Generic;
using System.IO;

namespace LabExceptions
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> noFile = new List<string>();
            List<string> badData = new List<string>();
            List<string> overflow = new List<string>();

            long sumOfProducts = 0;
            int validCount = 0;

            for (int i = 10; i < 30; i++)
            {
                string fileName = $"{i}.txt";

                try
                {
                    using (StreamReader sr = File.OpenText(fileName))
                    {
                        string line1 = sr.ReadLine();
                        string line2 = sr.ReadLine();

                        int a = int.Parse(line1);
                        int b = int.Parse(line2);

                        int product = checked(a * b);

                        sumOfProducts += product;
                        validCount++;
                        Console.WriteLine($"Файл {fileName}: добуток {product}");
                    }
                }
                catch (FileNotFoundException)
                {
                    noFile.Add(fileName);
                }
                catch (OverflowException)
                {
                    overflow.Add(fileName);
                }
                catch (Exception)
                {
                    badData.Add(fileName);
                }
            }

            try
            {
                double average = (double)sumOfProducts / validCount;
                if (double.IsNaN(average)) throw new ArithmeticException();
                Console.WriteLine($"\nСереднє арифметичне успішних добутків: {average}");
            }
            catch
            {
                Console.WriteLine("\nНе вдалося обчислити середнє (немає коректних даних).");
            }

            try
            {
                File.WriteAllLines("no_file.txt", noFile);
                File.WriteAllLines("bad_data.txt", badData);
                File.WriteAllLines("overflow.txt", overflow);
                Console.WriteLine("\nЗвітні файли успішно створено.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неможливо створити файли звітів. {ex.Message}");
                return;
            }

            Console.ReadKey();
        }
    }
}