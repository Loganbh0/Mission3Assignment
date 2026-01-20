int option = 0;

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

        }

        if (option == 2)
        {

        }

        if (option == 3)
        {

        }

        if (option == 4)
        {

        }
    }
    else
    {
        Console.WriteLine("Please enter a valid selection.");
    }
}