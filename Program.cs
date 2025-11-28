  
using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Collections.Generic;
using System.Text.Json.Serialization;



namespace JSON
{

   public class Book
    {   [JsonIgnore]
         public int PublishingHouseId { get; set; }
        [JsonPropertyName ("Name")]
        public string Title { get; set; }
        public PublishingHouse PublishingHouse { get; set; }
    }
    


  public class PublishingHouse  
    {
        public int Id { get; set; }
        public string Name   {get; set; }
        public string Adress {get; set; }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            string FileName = "data.json";
            string jsonContent = File.ReadAllText(FileName);
            var books =  JsonSerializer.Deserialize <List<Book>>(jsonContent);
            foreach (var book in books)
            {
                Console.WriteLine($"Name:{book.Title} - ID: {book.PublishingHouse.Id} - publishing house: {book.PublishingHouse.Name}");
            }

            Console.ReadLine();

        }
    }
}