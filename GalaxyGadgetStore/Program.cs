using System;
using GalaxyGadgetStore.Interfaces;
using GalaxyGadgetStore.Factories;
using GalaxyGadgetStore.Store;

namespace GalaxyGadgetStore
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Galaxy Gadget Store!");
            Console.WriteLine("Choose a brand:");
            Console.WriteLine("1. Samsung");
            Console.WriteLine("2. Apple");
            Console.Write("Enter choice: ");

            string choice = Console.ReadLine();

            IGadgetFactory factory;

            if (choice == "1")
            {
                factory = new SamsungFactory();
            }
            else if (choice == "2")
            {
                factory = new AppleFactory();
            }
            else
            {
                Console.WriteLine("Invalid choice. Defaulting to Samsung.");
                factory = new SamsungFactory();
            }

            // Create store using selected factory
            GalaxyGadget store = new GalaxyGadget(factory);

            // Display gadgets
            store.DisplayGadgets();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}