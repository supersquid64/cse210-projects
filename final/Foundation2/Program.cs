using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
        {
            Address address1 = new Address("123 Main Street", "Rexburg", "Idaho", "USA");
            Customer customer1 = new Customer("John Smith", address1);

            Address address2 = new Address("45 King Street", "Toronto", "Ontario", "Canada");
            Customer customer2 = new Customer("Sarah Johnson", address2);

            Order order1 = new Order(customer1);
            order1.AddProduct(new Product("Keyboard", "K102", 45.99, 1));
            order1.AddProduct(new Product("Mouse", "M205", 19.99, 2));
            order1.AddProduct(new Product("Mouse Pad", "MP301", 12.50, 1));

            Order order2 = new Order(customer2);
            order2.AddProduct(new Product("Monitor", "MN450", 179.99, 1));
            order2.AddProduct(new Product("Headphones", "H220", 59.99, 2));

            Console.WriteLine("ORDER 1");
            Console.WriteLine(order1.GetPackingLabel());
            Console.WriteLine(order1.GetShippingLabel());
            Console.WriteLine($"Total Price: ${order1.GetTotalCost():F2}");

            Console.WriteLine("\nORDER 2");
            Console.WriteLine(order2.GetPackingLabel());
            Console.WriteLine(order2.GetShippingLabel());
            Console.WriteLine($"Total Price: ${order2.GetTotalCost():F2}");
        }
}