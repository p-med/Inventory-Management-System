class InventoryTracker // Main class declaration
{
    // Initial variables
    static List<string> items = new List<string>();
    static List<float> price = new List<string>();
    static List<float> stock = new List<string>();

        static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Inventory Manager");
            Console.WriteLine("1. Add new item");
            Console.WriteLine("2. Sell an item");
            Console.WriteLine("3. Restock an item");
            Console.WriteLine("4. View all items");
            Console.WriteLine("5. Remove item from inventory");
            Console.WriteLine("6. Exit");
Console.WriteLine("What would you like to do? (choose 1-6)");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddItem();
                    break;
                case "2":
                    SellItem();
                    break;
                case "3":
                    RestockItem();
                    break;
                case "4":
                    ViewItems();
                    break;
                case "5":
                    RemoveItem();
                    break;
                case "6":
                    return;
                default:
                    Console.WriteLine("Invalid choice, try again.");
                    break;
            }
        }
    }
}