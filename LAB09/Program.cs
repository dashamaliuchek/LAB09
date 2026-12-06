using System;
using LAB09;

namespace LAB09
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Folder folder1 = new Folder("Мои документы", "1234");
            Folder folder2 = new Folder("Музыка", "5678");

            
            TextDocument text = new TextDocument("Конспект", ".txt", 0.5, DateTime.Now, "Текст лекции...", "Иван", 5);
            Photo photo = new Photo("Природа", ".jpg", 2.5, DateTime.Now, "", 1920, 1080, "pass123");

            folder1.AddFile(text);
            folder1.AddFile(photo);

           
            Video video = new Video("Фильм", ".mp4", 1500, DateTime.Now, "", 7200, "1920x1080", "qwerty");
            Audio audio = new Audio("Песня", ".mp3", 8.5, DateTime.Now, "", 240, 320);

            folder2.AddFile(video);
            folder2.AddFile(audio);

           
            Console.WriteLine($"\nРазмер папки 1: {folder1.CalculateTotalSize()} МБ");
            Console.WriteLine($"Размер папки 2: {folder2.CalculateTotalSize()} МБ");
            Console.WriteLine($"Папки равны по размеру? {folder1 == folder2}");

           
            Console.WriteLine("\n--- Добавление папки в папку ---");
            folder1.AddFolder(folder2);

            
            Console.WriteLine("\n--- Открытие файлов ---");
            text.Open();  
            audio.Open(); 

            
            photo.Open(); 
            video.Open();

            
            Console.WriteLine("\n--- Открытие папки ---");
            folder1.Open(); 

            Console.ReadLine();
        }
    }
}