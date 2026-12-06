using System;

namespace LAB09
{
    
    public class Photo : File, IEncrypted
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public string Password { get; set; } 

        public Photo(string name, string ext, double size, DateTime date, string content, int width, int height, string password)
            : base(name, ext, size, date, content)
        {
            Width = width;
            Height = height;
            Password = password;
        }

        public override void Open()
        {
            Console.Write($"Введите пароль для фото {Name}: ");
            string input = Console.ReadLine();

            if (input == Password)
            {
                Console.WriteLine($"Фото {Name} открыто. Разрешение: {Width}x{Height}");
            }
            else
            {
                Console.WriteLine("Неверный пароль! Доступ запрещен.");
            }
        }
    }
}