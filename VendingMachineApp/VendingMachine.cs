using System;
using System.Collections.Generic;

namespace VendingMachineApp
{
    public class VendingMachine
    {
        public List<Product> Products { get; set; }
        public int MoneyPool { get; set; }

        public VendingMachine()
        {
            Products = new List<Product>();
            MoneyPool = 0;

            // Här fyller den maskinen med 7 produkter vid när man startar  
            Products.Add(new Drink("Coca Cola", 25));
            Products.Add(new Drink("Fanta", 25));
            Products.Add(new Drink("Ramlösa", 15));
            Products.Add(new Snack("Chips", 20));
            Products.Add(new Snack("Snickers", 15));
            Products.Add(new Toy("Leksaksbil", 50));
            Products.Add(new Toy("Vattenpistol", 100));
        }

        public void InsertMoney(int amount)
        {
            // Felhante Acceptera endast en specefik summa eller pengar
            if (amount == 5 || amount == 10 || amount == 20 || amount == 50)
            {
                MoneyPool += amount;
                Console.WriteLine($"Du lade i {amount} kr. Totalt saldo: {MoneyPool} kr.");
            }
            else
            {
                Console.WriteLine("Ogiltig summa! Automaten tar bara emot 5, 10, 20 och 50 kr.");
            }
        }

        public void ShowProducts()
        {
            Console.WriteLine("\nProdukter i automaten");
            for (int i = 0; i < Products.Count; i++)
            {
                Console.Write($"{i + 1}. ");
                Products[i].Examine(); 
                // Anropar Examine() från klassen produkt
            }
            Console.WriteLine("-");
        }

        public void Purchase(int productNumber)
        {
            int index = productNumber - 1; 
            // Listor som man gör börjar på 0, så man måste drar bort 1 från användarens val

            if (index >= 0 && index < Products.Count) 
                // Här kontrollerar den att produkten finns
            {
                Product selectedProduct = Products[index];

                if (MoneyPool >= selectedProduct.Price) 
                    // Här gör den felhantering och kollar om man har råd
                {
                    MoneyPool -= selectedProduct.Price;
                    Console.WriteLine($"\nDu köpte en {selectedProduct.Name}!");
                    selectedProduct.Use(); 
                    // Visar hur produkten används
                    Console.WriteLine($"Ditt nya saldo är: {MoneyPool} kr.");
                }
                else
                {
                    Console.WriteLine($"\nFör lite pengar! {selectedProduct.Name} kostar {selectedProduct.Price} kr, men du har bara {MoneyPool} kr.");
                }
            }
            else
            {
                Console.WriteLine("\nOgiltigt produktnummer.");
            }
        }

        public void EndTransaction()
        {
            Console.WriteLine($"\nTransaktion avslutad. Du får tillbaka {MoneyPool} kr i växel.");
            MoneyPool = 0; // Nollställ saldot
        }
    }
}
