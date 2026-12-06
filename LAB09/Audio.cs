using System;

namespace LAB09
{
    public class Audio : File
    {
        public int DurationSec { get; set; }
        public int Bitrate { get; set; }

        public Audio(string name, string ext, double size, DateTime date, string content, int duration, int bitrate)
            : base(name, ext, size, date, content)
        {
            DurationSec = duration;
            Bitrate = bitrate;
        }

        public override void Open()
        {
            Console.WriteLine($"Открыт аудиофайл {Name}{Extension}. Длительность: {DurationSec} сек, Битрейт: {Bitrate}");
        }
    }
}