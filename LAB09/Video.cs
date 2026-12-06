using System;

namespace LAB09
{
    public class Video : File, IEncrypted
    {
        public int DurationSec { get; set; }
        public string Resolution { get; set; }
        public string Password { get; set; }

        public Video(string name, string ext, double size, DateTime date, string content, int duration, string res, string password)
            : base(name, ext, size, date, content)
        {
            DurationSec = duration;
            Resolution = res;
            Password = password;
        }

        public override void Open()
        {
            Console.Write($"Введите пароль для видео {Name}: ");
            string input = Console.ReadLine();

            if (input == Password)
            {
                Console.WriteLine($"Видео {Name} открыто. Длительность: {DurationSec} сек, Разрешение: {Resolution}");
            }
            else
            {
                Console.WriteLine("Неверный пароль! Доступ запрещен.");
            }
        }
    }
}