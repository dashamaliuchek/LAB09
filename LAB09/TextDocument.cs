using System;

namespace LAB09
{
    public class TextDocument : File
    {
        public string Author { get; set; }
        public int Pages { get; set; }

        public TextDocument(string name, string ext, double size, DateTime date, string content, string author, int pages)
            : base(name, ext, size, date, content)
        {
            Author = author;
            Pages = pages;
        }

        public override void Open()
        {
            Console.WriteLine($"Открыт текстовый документ {Name}{Extension}. Автор: {Author}, Страниц: {Pages}");
            Console.WriteLine($"Содержимое: {Content}");
        }
    }
}