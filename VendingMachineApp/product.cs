using System;

namespace VendingMachineApp
{
    //Den här är en mall för alla produkter och den är abstract för att man kan inte köpa bara en produkt
    public abstract class Product
    {
        // Här skapar jag properties 
        public string Name { get; set; }
        public int Price { get; set; }

        // Här bestämmer den för att sätta namn och pris när produkten skapas
        public Product(string name, int price)
        {
            Name = name;
            Price = price;
        }

        // för att undersöka produkten
        public virtual void Examine()
        {
            Console.WriteLine($"{Name} - {Price} kr");
        }


     
        public abstract void Use();
    }
}