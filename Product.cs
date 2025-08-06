using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QalanTapsiriq.Models
{
    class Product
    {
        public string Brandname;
        public string Model;
        public double Price;
        public double Cost;
        public double Income;
        public int Count;


        public Product(string brandname, string model, double price, double cost, int count)
        {
            Brandname = brandname;
            Model = model;
            Price = price;
            Cost = cost;
            Income = 0;
            Count = count;


            if(count < 0)
            {
                count = 0;
            }
        }



        public void Printinfo()
        {
            Console.WriteLine($"Brand: {Brandname} , Model: {Model} , Price: {Price} , Cost: {Cost} , Income: {Income} " +
                $"Count: {Count} ");
        }

        public void Sale(int count)
        {
            if (count <= 0)
            {
                Console.WriteLine($"{count} this amount of product can not be bought!");
            }

            
            if (Count >= count)
            {
                double profit = (Price - Cost) * count;
                Income += profit;
                Count -= count;
                Console.WriteLine($"{Count} things are in stock. {Income} manat increased");
            }
            else
            {
                return;
            }
        }

        public void Refill(int count)
        {
            if (count>0)
            {
                Count += count;
                Console.WriteLine($"{count} amount of things were added to storage. New number : {Count}");
            }
            else
            {
                Console.WriteLine("0 or less than 0 amount of product can not be added to storage");
            }
        }





    }
}
