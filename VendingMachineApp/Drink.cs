using System;
using System.Runtime.Intrinsics.X86;

namespace VendingMachineApp
{
    public class Drink : Product
    {
        // base(name, price) skickar vidare informationen till den andra klassen produkt
        public Drink(string name, int price) : base(name, price) { }

        //Här skriver jag override för att ändra på use.Och den ser till att en dricka ska drickas
        public override void Use()
        {
            Console.WriteLine($"Du dricker {Name}.!");
        }
    }
}