using System;

namespace VendingMachineApp
{
    public class Toy : Product
    {
        public Toy(string name, int price) : base(name, price) { }

        public override void Use()
        {
            Console.WriteLine($"Du leker med din nya {Name}.!");
        }
    }
}