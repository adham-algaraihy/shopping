using System;
using System.Collections.Generic;

namespace shopping
{
    internal class Program
    {
        static List<string> Item = new List<string>();
        static List<string> Price = new List<string>();

        static void Main(string[] args)
        {
            Console.WriteLine("1- Add item");
            Console.WriteLine("2- Remove item");
            Console.WriteLine("3- View item from cart");
            Console.WriteLine("4- Checkout");
            Console.WriteLine("5- undo last action");
            Console.WriteLine("6- Exit");

            Console.WriteLine("enter your choice from 1 to 6: ");
            int choice = int.Parse(Console.ReadLine());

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
                    Environment.Exit(0);
                    break;

                default:
                    Console.WriteLine("invalid choice");
                    break;
            }
        } 

        public static void AddItem()
        {
            Console.Write("enter item to add: ");
            string item = Console.ReadLine();
            Item.Add(item);

            Console.WriteLine("enter price to add: ");
            string price = Console.ReadLine();
            Price.Add(price);
            Console.WriteLine($"{item} added to cart.");
        }

        public static void RemoveItem()
        {
            Console.WriteLine("enter item to remove: ");
            string item = Console.ReadLine();
            int index = Item.IndexOf(item);
            if (index != -1)
            {
                Item.RemoveAt(index);
                if (index < Price.Count)
                    Price.RemoveAt(index);
                Console.WriteLine($"{item} removed from cart.");
            }
            else
            {
                Console.WriteLine($"{item} not found in cart.");
            }
        }

        public static void ViewItems()
        {
            Console.WriteLine("Items in cart:");
            foreach (var item in Item)
            {
                Console.WriteLine(item);
            }
        }

        public static void Checkout()
        {
            Console.WriteLine("Items in cart:");
            for (int i = 0; i < Item.Count; i++)
            {
                Console.WriteLine($"{Item[i]} - {Price[i]}");
            }
        }

        public static void UndoLastAction()
        {
            if (Item.Count > 0)
            {
                string lastItem = Item[Item.Count - 1];
                Item.RemoveAt(Item.Count - 1);
                Price.RemoveAt(Price.Count - 1);
                Console.WriteLine($"{lastItem} removed from cart.");
            }
            else
            {
                Console.WriteLine("No items to undo.");
            }
        }
    }
}