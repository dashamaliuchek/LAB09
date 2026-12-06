using System;

namespace LAB09
{
    public class File
    {
        public string Name { get; set; }
        public string Extension { get; set; }
        public double SizeMB { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Content { get; set; }

        public File(string name, string ext, double size, DateTime date, string content)
        {
            Name = name;
            Extension = ext;
            SizeMB = size;
            CreatedDate = date;
            Content = content;
        }

        public virtual void Open()
        {
            Console.WriteLine($"Открыт файл: {Name}{Extension}");
        }

        public override string ToString()
        {
            return $"{Name}{Extension} (Размер: {SizeMB} МБ, Создан: {CreatedDate.ToShortDateString()})";
        }
    }
}