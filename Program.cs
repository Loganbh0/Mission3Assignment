using Mission3Assignment;
using System.ComponentModel;

int option = 0;
List<FoodItem> foodList = new List<FoodItem>();

while (option != 4)
{
    Console.WriteLine("Please select a menu option: ");
    Console.WriteLine("Press 1 to add food items");
    Console.WriteLine("Press 2 to delete food items");
    Console.WriteLine("Press 3 to print a list of current food items");
    Console.WriteLine("Press 4 to exit the program");

    string entry = Console.ReadLine();

    if (int.TryParse(entry, out option))
    {
        if (option == 1)
        {
            Console.WriteLine("What is the name of the item?");
            string itemName = Console.ReadLine();
            Console.WriteLine("What is the category of the item?");
            string itemCategory = Console.ReadLine();
            Console.WriteLine("What is the quantity of the item?");
            int itemQuantity = int.Parse(Console.ReadLine());
            Console.WriteLine("What is the expiration date of the item?");
            string expirationDate = Console.ReadLine();

            FoodItem item = new FoodItem(itemName, itemCategory, itemQuantity, expirationDate);
            foodList.Add(item);
        }

        if (option == 2)
        {
            Console.WriteLine("What is the name of the item you want to remove?");
            string removeName = (Console.ReadLine());
            FoodItem found = foodList.Find(item => item.itemName == removeName);
            if (found != null) foodList.Remove(found);
            else Console.WriteLine("Sorry, that item does not exist.");
        }

        if (option == 3)
        {
            for (int i = 0; i < foodList.Count; i++)
            {
                Console.WriteLine(foodList[i].itemName + "; " + foodList[i].itemQuantity + "; " + foodList[i].itemCategory + "; " + foodList[i].expirationDate);
            }
        }

        else if (option == 4)
        {
            Console.WriteLine("Thank you for using the Food Bank Inventory System!");
            return;
        }
    }
    else
    {
        Console.WriteLine("Please enter a valid selection.");
    }
}