using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlaBla;
using QalanTapsiriq.Models;

namespace Qalantapsiriq
{
    internal class Program
    {
        static void Main()
        {
            Product product = new Product("Samsung", "Galaxy", 3000, 2300, 5);
            product.Printinfo();
            product.Sale(2);
            product.Printinfo();
            product.Refill(5);
            product.Printinfo();
            product.Sale(8);

            Phone phone = new Phone("Apple", "Iphone", 4000, 2200, 15, 16,"q");
            Console.WriteLine($"bu telefon {phone.Brandname} brandidir. {phone.Model} modelidir. {phone.Cost} qiymetidir. {phone.Color} rengidir");

        }
    }


}
