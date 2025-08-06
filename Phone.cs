using QalanTapsiriq.Models;
using System.Security.Cryptography.X509Certificates;

namespace BlaBla
{
    internal class Phone : Product
    {
            public int RAM { get; set;}

            private string color;
            public string Color
            {
                get { 
                        return color; 
                    }
                set
                {
                    if(value.Length<2)
                        color = "Black";  
                    else
                        color = value;
                }
            }

            public double Balance { get; private set; }
            public Phone(string brandName, string model, double price, double cost, int count, int ram, string color )
                : base(brandName, model, price, cost, count)
            {
                RAM = ram;
                Color = color;  
                Balance = 0;
            }


            public void Call(int seconds)
            {
                if(Balance >= seconds * 0.1)
            {
                Console.WriteLine("Zeng edildi");
            }
            else
            {
                Console.WriteLine("Balansda kifayet qeder vesait qalmiyib");
            }
            }


            public void Pay(int money)
            {
                Balance += money;
                Console.WriteLine($"Balans artdi. {Balance}teze balansimizdir.");
            }
    }
    
}
