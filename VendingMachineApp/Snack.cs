using System;

namespace VendingMachineApp
{
    public class Snack : Product
    {
        public Snack(string name, int price) : base(name, price) { }

       
        public override void Use()
        {
            Console.WriteLine($"Du äter {Name}.!");
        }
    }
}