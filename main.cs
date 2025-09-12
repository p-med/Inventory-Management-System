class InventoryTracker // Main class declaration

{
    // Initial variables
    static List<string> items = new List<string>(); // Items
    static List<float> price = new List<float>(); // Prices
    static List<float> stock = new List<float>(); // Stock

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

    // AddItem function
    static void AddItem()
    {
        Console.WriteLine("Enter item name: ");
        string item = Console.ReadLine();
        items.Add(item);
        Console.WriteLine("Enter item price: ");
        int item_price = int.Parse(Console.ReadLine());
        price.Add(item_price);
        Console.WriteLine("Enter item stock: ");
        int units = int.Parse(Console.ReadLine());
        stock.Add(units);
    }
    // Sell Item function
    static void SellItem()
    {
        // If there are no items logged into the system stop the function
        if (items.Count == 0)
        {
            Console.WriteLine("There are no items registered.");
        }

        Console.WriteLine("Enter item number: ");
        string item = Console.ReadLine();
        if (int.TryParse(item, out int itemNumber) && itemNumber > 0 && itemNumber <= items.Count)
        {
            Console.WriteLine("Enter amount to sell: ");
            string amount = Console.ReadLine();
            if (int.TryParse(amount, out int sellAmount))
            {
                if (stock[itemNumber - 1] - sellAmount <= 0)
                {
                    Console.WriteLine("Item is now empty.");
                    stock[itemNumber - 1] = stock[itemNumber - 1] - sellAmount;
                    Console.WriteLine($"Item '{items[itemNumber - 1]}' selled.");
                }
                else
                {
                    stock[itemNumber - 1] = stock[itemNumber - 1] - sellAmount;
                    Console.WriteLine($"Item '{items[itemNumber - 1]}' selled.");
                }
            }
            else
            {
                Console.WriteLine("Invalid amount.");
            }
        }
        else
        {
            Console.WriteLine("Invalid item number");
            Console.WriteLine("Do you want to view all available items? \n 1. Yes\n 2. No");
            string option = Console.ReadLine();
            if (option == "1")
            {
                ViewItems();
            }
        }
    }
    static void RestockItem()
    {
        // If there are no items logged into the system stop the function
        if (items.Count == 0)
        {
            Console.WriteLine("There are no items registered.");
        }

        Console.WriteLine("Enter item number: ");
        string item = Console.ReadLine();
        if (int.TryParse(item, out int itemNumber) && itemNumber > 0 && itemNumber <= items.Count)
        {
            Console.WriteLine("Enter restock amount: ");
            string stockStr = Console.ReadLine();
            if (int.TryParse(stockStr, out int stockAmount))
            {
                stock[itemNumber - 1] = stock[itemNumber - 1] + stockAmount;
                Console.WriteLine($"Item '{items[itemNumber - 1]}' restocked.");
            }
            else
            {
                Console.WriteLine("Invalid amount.");
            }
        }
    }

    static void ViewItems()
    {
        // If there are no items logged into the system stop the function
        if (items.Count == 0)
        {
            Console.WriteLine("There are no items registered.");
        }
        Console.WriteLine("Items:");
        for (int i = 0; i < items.Count; i++)  // Fixed condition: i < tasks.Count
        {
            float currentStock = stock[i];
            Console.WriteLine($"{i + 1}. {items[i]}: {currentStock}");
        }
    }

    static void RemoveItem()
    {
        // If there are no items logged into the system stop the function
        if (items.Count == 0)
        {
            Console.WriteLine("There are no items registered.");
        }

        Console.WriteLine("Select item (Provde number):");
        string item = Console.ReadLine();
        if (int.TryParse(item, out int itemNumber) && itemNumber > 0 && itemNumber <= items.Count)
        {
            Console.WriteLine("Deleting name...");
            items.RemoveAt(itemNumber - 1);
            Console.WriteLine("Deleting stock numbers...");
            stock.RemoveAt(itemNumber - 1);
            Console.WriteLine("Deleting price...");
            price.RemoveAt(itemNumber - 1);
        }
        else
        {
            Console.WriteLine("Invalid item number");
            Console.WriteLine("Do you want to view all available items? \n 1. Yes\n 2. No");
            string option = Console.ReadLine();
            if (option == "1")
            {
                ViewItems();
            }
        }
    }
}