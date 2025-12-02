using Airport.Models;

var airplanes = new List<Airplane>();

bool exit = false;
while (!exit)
{
    Console.WriteLine();
    Console.WriteLine("===== AIRPLANE MANAGEMENT MENU =====");
    Console.WriteLine("1. Add airplanes (until command END)");
    Console.WriteLine("2. List all airplanes");
    Console.WriteLine("3. Search airplanes for destination");
    Console.WriteLine("4. Save and Exit");
    Console.WriteLine("====================================");

    Console.Write("Choose option (1-4): ");
    string choice = Console.ReadLine();

    Console.WriteLine();

    switch (choice)
    {
        case "1":
            AirplaneManager.AddAirplanes(airplanes);
            break;

        case "2":
            AirplaneManager.ListAirplanes(airplanes);
            break;

        case "3":
            AirplaneManager.ListAirplanes(AirplaneManager.FindAirplanesByDistance(airplanes));
            break;

        case "4":
            AirplaneRepository.SaveToFile(airplanes);
            Console.WriteLine("Data saved to airplanes.txt. Exiting...");
            exit = true;
            break;

        default:
            Console.WriteLine("Invalid option. Please choose 1-4.");
            break;
    }
}