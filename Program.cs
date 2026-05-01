using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace CinemaMedia
{
    abstract class MediaProduct
    {
        public string Title { get; set; }
        public decimal BasePrice { get; set; }

        public MediaProduct(string title, decimal basePrice)
        {
            Title = title;
            BasePrice = basePrice;
        }

        public abstract void ShowInfo();
        public abstract decimal CalculatePrice();
    }

    abstract class FilmCategory : MediaProduct
    {
        public string Genre { get; set; }
        public FilmCategory(string title, decimal basePrice, string genre)
            : base(title, basePrice)
        {
            Genre = genre;
        }
    }

    abstract class DocumentaryCategory : MediaProduct
    {
        public string Topic { get; set; }
        public DocumentaryCategory(string title, decimal basePrice, string topic)
            : base(title, basePrice)
        {
            Topic = topic;
        }
    }

    interface IReservable
    {
        void Reserve(string customerName);
    }

    interface IRating
    {
        void Rate(int stars);
    }

    sealed class ActionFilm : FilmCategory, IReservable
    {
        public ActionFilm(string title, decimal basePrice)
            : base(title, basePrice, "Action") { }

        public override void ShowInfo()
        {
            Console.WriteLine($"[Action Film] {Title} - {Genre}, Price: {BasePrice:C}");
        }

        public override decimal CalculatePrice() => BasePrice + 50;

        public void Reserve(string customerName)
        {
            Console.WriteLine($"{customerName} reserved a ticket for '{Title}'");
        }
    }

    sealed class HistoryDoc : DocumentaryCategory, IRating
    {
        private List<int> Ratings = new();

        public HistoryDoc(string title, decimal basePrice)
            : base(title, basePrice, "History") { }

        public override void ShowInfo()
        {
            Console.WriteLine($"[Documentary] {Title} - Topic: {Topic}, Base Price: {BasePrice:C}");
        }

        public override decimal CalculatePrice() => BasePrice;

        public void Rate(int stars)
        {
            Ratings.Add(stars);
            Console.WriteLine($"Rated {Title} with {stars} stars. Average: {AverageRating():0.0}");
        }

        public double AverageRating() => Ratings.Count == 0 ? 0 : (double)Ratings.Sum() / Ratings.Count;
    }

    class MediaProductDto
    {
        public string Title { get; set; } = "";
        public decimal FinalPrice { get; set; }
        public string Category { get; set; } = "";
        public string ExtraInfo { get; set; } = "";
    }

    class MediaManager
    {
        public void DisplayMedia(MediaProduct product)
        {
            product.ShowInfo();
            Console.WriteLine($"Final price: {product.CalculatePrice():C}\n");
        }

        public static MediaProductDto ToDto(MediaProduct product)
        {
            return new MediaProductDto
            {
                Title = product.Title,
                FinalPrice = product.CalculatePrice(),
                Category = product switch
                {
                    ActionFilm => "ActionFilm",
                    HistoryDoc => "HistoryDoc",
                    _ => "Unknown"
                },
                ExtraInfo = product switch
                {
                    ActionFilm af => $"Genre: {af.Genre}",
                    HistoryDoc hd => $"Topic: {hd.Topic}, AvgRating: {hd.AverageRating():0.0}",
                    _ => ""
                }
            };
        }
    }

    class Program
    {
        static void Main()
        {
            List<MediaProduct> mediaList = new()
            {
                new ActionFilm("Guardians of Kyiv", 120),
                new HistoryDoc("Ukraine's Heritage", 100),
                new ActionFilm("Dnipro Avengers", 150),
                new HistoryDoc("Carpathian Legends", 90)
            };

            MediaManager manager = new();

            Console.WriteLine("=== Media Catalog ===\n");
            foreach (var media in mediaList)
            {
                manager.DisplayMedia(media);

                if (media is IReservable reservable)
                    reservable.Reserve("Ivan");

                if (media is IRating rateable)
                    rateable.Rate(4);
            }

            Console.WriteLine("\n=== Sorted by Price ===\n");
            var sorted = mediaList.OrderBy(m => m.CalculatePrice());
            foreach (var media in sorted)
            {
                Console.WriteLine($"{media.Title}: {media.CalculatePrice():C}");
            }

            Console.WriteLine("\n=== Average Price ===");
            decimal avgPrice = mediaList.Average(m => m.CalculatePrice());
            Console.WriteLine($"Average price of all media: {avgPrice:C}");

            Console.WriteLine("\n=== Rating Summary ===");
            foreach (var media in mediaList)
            {
                if (media is HistoryDoc doc)
                {
                    Console.WriteLine($"{doc.Title} - Average Rating: {doc.AverageRating():0.0}");
                }
            }

            // Збереження
            var dtos = mediaList.Select(MediaManager.ToDto).ToList();
            string json = JsonSerializer.Serialize(dtos, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("media_export.json", json);
            Console.WriteLine("\nMedia successfully saved to media_export.json");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}