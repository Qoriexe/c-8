using System;

namespace c_8
{
    class Product
    {
        public int Id;
        public string Name;
        public double Price;
        public bool Nuts;
        public string Image;
        public bool Vegeterian;
        public int Spiciness;
        public string Category;

        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Price: {Price}");
            Console.WriteLine($"Nuts: {Nuts}");
            Console.WriteLine($"Image: {Image}");
            Console.WriteLine($"Vegeterian: {Vegeterian}");
            Console.WriteLine($"Spiciness: {Spiciness}");
            Console.WriteLine($"Category: {Category}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Product product = new Product();

            product.Id = 1;
            product.Name = "Pizza";
            product.Price = 25;
            product.Nuts = false;
            product.Image = "pizza.jpg";
            product.Vegeterian = true;
            product.Spiciness = 3;
            product.Category = "Fast Food";

            product.ShowInfo();
        }

    }
}