using System;
using System.Collections.Generic;
class Product
{
    public int Id { get; set; }
     public string Name { get; set; }
    public double Price { get; set; }
    public int Stock { get; set; }

    public Product(int id, string name, double price, int stock)
    {
        Id = id;
        Name = name;
        Price = price;
        Stock = stock;
    }
}
class ProductService
{
    private List<Product> products = new List<Product>();
    public void AddProduct(Product product)
    {
        products.Add(product);
        Console.WriteLine("Product Added Successfully");
    }
    public void ListProducts()
    {
        Console.WriteLine("\nProduct List:");

        foreach (Product p in products)
        {
            Console.WriteLine(
                $"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}, Stock: {p.Stock}"
            );
        }
    }

    // Find Product
    public Product FindProduct(int id)
    {
        foreach (Product p in products)
        {
            if (p.Id == id)
            {
                return p;
            }
        }

        return null;
    }
}

class Program
{
    static void Main()
    {
        ProductService service = new ProductService();

        // Add Products
        service.AddProduct(new Product(1, "Laptop", 70000, 84));
        service.AddProduct(new Product(2, "HeadSet", 500, 50));
        service.AddProduct(new Product(3, "Keypad", 15000, 65));
        service.ListProducts();

        Product found = service.FindProduct(2);

        if (found != null)
        {
            Console.WriteLine("\nProduct Found:");
            Console.WriteLine(
                $"ID: {found.Id}, Name: {found.Name}, Price: {found.Price}, Stock: {found.Stock}"
            );
        }
        else
        {
            Console.WriteLine("Product Not Found");
        }
    }
}