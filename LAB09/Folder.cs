using System;
using System.Collections.Generic;

namespace LAB09
{
    
    public class Folder : File, IEncrypted
    {
        public string Password { get; set; }

        
        private List<File> files;

        
        public Folder(string name, string password)
            : base(name, "folder", 0, DateTime.Now, "") 
        {
            Password = password;
            files = new List<File>();
        }

        
        public override void Open()
        {
            Console.Write("Введите пароль для открытия папки: ");
            string input = Console.ReadLine();

            if (input == Password)
            {
                Console.WriteLine("Папка открыта. Содержимое:");
                foreach (File f in files)
                {
                    Console.WriteLine($" - {f.ToString()}");
                }
            }
            else
            {
                Console.WriteLine("НЕВЕРНЫЙ ПАРОЛЬ! Доступ к папке запрещен.");
            }
        }

        
        public void AddFile(File file)
        {
            foreach (File f in files)
            {
                if (f.Name == file.Name)
                {
                    Console.WriteLine($"Ошибка: Файл {file.Name} уже есть в папке!");
                    return;
                }
            }
            files.Add(file);
            Console.WriteLine($"Файл {file.Name} добавлен.");
        }

        
        public void AddFolder(Folder folder)
        {
            files.Add(folder);
            Console.WriteLine($"Папка {folder.Name} добавлена в текущую папку.");
        }

        
        public void DeleteFile(string name)
        {
            for (int i = 0; i < files.Count; i++)
            {
                if (files[i].Name == name)
                {
                    files.RemoveAt(i);
                    Console.WriteLine($"Элемент {name} удален.");
                    return;
                }
            }
            Console.WriteLine($"Элемент с именем {name} не найден.");
        }

       
        public double CalculateTotalSize()
        {
            double total = 0;
            foreach (File f in files)
            {
                total += f.SizeMB;
            }
            return total;
        }

       
        public List<Video> GetAllVideos()
        {
            List<Video> videos = new List<Video>();
            foreach (File f in files)
            {
                
                if (f is Video v)
                {
                    videos.Add(v);
                }
            }
            return videos;
        }

      
        public static bool operator ==(Folder f1, Folder f2)
        {
            return f1.CalculateTotalSize() == f2.CalculateTotalSize();
        }

        public static bool operator !=(Folder f1, Folder f2)
        {
            return !(f1 == f2);
        }

        
        public override bool Equals(object obj)
        {
            if (obj is Folder f) return this == f;
            return false;
        }

        public override int GetHashCode()
        {
            return CalculateTotalSize().GetHashCode();
        }
    }
}