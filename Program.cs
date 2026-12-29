using System;
using System.Collections.Generic;

namespace shopping
{
    internal class Program
    {
        static List<string> Items = new List<string>();
        static List<decimal> Prices = new List<decimal>();

        
        static Stack<(string Action, string Item, decimal Price)> History = new Stack<(string, string, decimal)>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n--- Shopping Cart Menu ---");
                Console.WriteLine("1- Add item");
                Console.WriteLine("2- Remove item");
                Console.WriteLine("3- View items in cart");
                Console.WriteLine("4- Checkout");
                Console.WriteLine("5- Undo last action");
                Console.WriteLine("6- Exit");

                Console.Write("Enter your choice (1-6): ");
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Please enter a valid number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddItem();
                        break;
                    case 2:
                        RemoveItem();
                        break;
                    case 3:
                        ViewItems();
                        break;
                    case 4:
                        Checkout();
                        break;
                    case 5:
                        UndoLastAction();
                        break;
                    case 6:
                        Console.WriteLine("Exiting app. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please choose from 1 to 6.");
                        break;
                }
            }
        }

        public static void AddItem()
        {
            Console.Write("Enter item to add: ");
            string item = Console.ReadLine();

            Console.Write("Enter price: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price < 0)
            {
                Console.WriteLine("Invalid price.");
                return;
            }

            Items.Add(item);
            Prices.Add(price);
            History.Push(("Add", item, price));

            Console.WriteLine($"{item} ({price:C}) added to cart.");
        }

        public static void RemoveItem()
        {
            Console.Write("Enter item to remove: ");
            string item = Console.ReadLine();
            int index = Items.IndexOf(item);

            if (index != -1)
            {
                decimal price = Prices[index];
                Items.RemoveAt(index);
                Prices.RemoveAt(index);
                History.Push(("Remove", item, price));

                Console.WriteLine($"{item} removed from cart.");
            }
            else
            {
                Console.WriteLine($"{item} not found in cart.");
            }
        }

        public static void ViewItems()
        {
            if (Items.Count == 0)
            {
                Console.WriteLine("Your cart is empty.");
                return;
            }

            Console.WriteLine("\nItems in cart:");
            decimal total = 0;
            for (int i = 0; i < Items.Count; i++)
            {
                Console.WriteLine($"- {Items[i]} : {Prices[i]}");
                total += Prices[i];
            }
            Console.WriteLine($"Total price: {total}");
        }

        public static void Checkout()
        {
            if (Items.Count == 0)
            {
                Console.WriteLine("Your cart is empty. Add items before checkout.");
                return;
            }

            Console.WriteLine("\n=== Order Summary ===");
            decimal total = 0;
            for (int i = 0; i < Items.Count; i++)
            {
                Console.WriteLine($"- {Items[i]} : {Prices[i]}");
                total += Prices[i];
            }
            Console.WriteLine("---------------------");
            Console.WriteLine($"Total to pay: {total}");
            Console.WriteLine("Checkout completed successfully! Thank you for shopping.");

            
            Items.Clear();
            Prices.Clear();
            History.Clear();
        }

        public static void UndoLastAction()
        {
            if (History.Count == 0)
            {
                Console.WriteLine("No actions to undo.");
                return;
            }

            var last = History.Pop();
            if (last.Action == "Add")
            {
                int index = Items.LastIndexOf(last.Item);
                if (index != -1)
                {
                    Items.RemoveAt(index);
                    Prices.RemoveAt(index);
                }
                Console.WriteLine($"Undo: removed '{last.Item}' from cart.");
            }
            else if (last.Action == "Remove")
            {
                Items.Add(last.Item);
                Prices.Add(last.Price);
                Console.WriteLine($"Undo: restored '{last.Item}' back to cart.");
            }
        }
    }
}
