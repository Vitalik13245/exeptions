using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text.RegularExpressions;

namespace LabImages
{
    class Program
    {
        static void Main(string[] args)
        {
            string currentDir = Directory.GetCurrentDirectory();
            string[] files = Directory.GetFiles(currentDir);

            Regex regexExtForImage = new Regex(@"^((bmp)|(gif)|(tiff?)|(jpe?g)|(png))$", RegexOptions.IgnoreCase);

            Console.WriteLine($"Обробка файлів у папці: {currentDir}");

            foreach (string fileName in files)
            {
                try
                {
                    using (Bitmap bitmap = new Bitmap(fileName))
                    {
                        bitmap.RotateFlip(RotateFlipType.RotateNoneFlipY);

                        string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                        string newName = $"{nameWithoutExt}-mirrored.gif";

                        bitmap.Save(newName, ImageFormat.Gif);
                        Console.WriteLine($"[OK] Оброблено: {Path.GetFileName(fileName)} -> {newName}");
                    }
                }
                catch (Exception)
                {
                    string ext = Path.GetExtension(fileName).TrimStart('.');

                    if (regexExtForImage.IsMatch(ext))
                    {
                        Console.WriteLine($"[ERROR] Файл пошкоджено або не є зображенням: {Path.GetFileName(fileName)}");

                    }
                    else
                    {
                    }
                }
            }

            Console.WriteLine("\nРоботу завершено. Натисніть Enter.");
            Console.ReadLine();
        }
    }
}