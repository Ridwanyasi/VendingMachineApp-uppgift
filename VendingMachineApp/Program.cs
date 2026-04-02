using System;

namespace VendingMachineApp
{
    class Program
    {
        static void Main(string[] args)
        {
            VendingMachine machine = new VendingMachine();
            bool isRunning = true;

            while (isRunning)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\nVälkommen till min varuautomaten");
                Console.WriteLine($"Ditt saldo: {machine.MoneyPool} kr");
                Console.WriteLine("1: Visa alla produkter");
                Console.WriteLine("2: Sätt in pengar (5, 10, 20, 50 kr)");
                Console.WriteLine("3: Köp en produkt");
                Console.WriteLine("4: Avsluta och få växel");
                Console.ResetColor();
                Console.Write("Välj ett alternativ: ");

                // TryParse hanterar fel om användaren skriver bokstäver
                if (int.TryParse(Console.ReadLine(), out int userChoice))
                {
                    switch (userChoice)
                    {
                        case 1:
                            machine.ShowProducts();
                            break;

                        case 2:
                            Console.Write("Vilken summa avpengar vill du sätta in? (5, 10, 20, 50): ");
                            if (int.TryParse(Console.ReadLine(), out int money))
                            {
                                machine.InsertMoney(money);
                            }
                            else
                            {
                                Console.WriteLine("Felaktig inmatning. Ange siffror.");
                            }
                            break;

                        case 3:
                            machine.ShowProducts();
                            Console.Write("Skriv numret på den produkt du vill köpa: ");
                            if (int.TryParse(Console.ReadLine(), out int productNumber))
                            {
                                machine.Purchase(productNumber);
                            }
                            else
                            {
                                Console.WriteLine("Felaktig inmatning. Ange produktens nummer (siffra).");
                            }
                            break;

                        case 4:
                            machine.EndTransaction();
                            isRunning = false; 
                            // Avbryter while loopen och så programmet stängs
                            break;

                        default:
                            Console.WriteLine("Ogiltigt val i menyn. Välj 1-4.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Skriv in en siffra (1-4).");
                }
            }
        }
    }
}