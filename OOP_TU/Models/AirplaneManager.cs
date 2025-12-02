namespace Airport.Models;

public static class AirplaneManager
{
    public static List<Airplane> FindAirplanesByDistance(List<Airplane> airplanes)
    {
        double distance = InputHelper.ReadDouble("Enter the distance to the destination (km): ", 0.0001);
        var result = new List<Airplane>();

        foreach (var plane in airplanes.Where(p => p.Class.FuelConsumptionPerKmPerSeat != default))
        {
            double totalFuelPerKm = plane.Class.FuelConsumptionPerKmPerSeat * plane.Class.SeatsCount;

            double maxRange = plane.Class.FuelTankCapacity / totalFuelPerKm;

            if (maxRange >= distance)
                result.Add(plane);
        }
        return result;
    }
    public static void AddAirplanes(List<Airplane> airplanes)
    {
        Console.WriteLine("Adding airplanes. Type 'END' for Manufacturer to stop.");

        while (true)
        {
            Console.Write("Manufacturer (or END to stop): ");
            string manufacturer = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(manufacturer))
            {
                Console.WriteLine("Manufacturer cannot be empty.");
                continue;
            }

            if (manufacturer.Equals("END", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Stopping airplane input.");
                break;
            }

            string model = InputHelper.ReadNonEmptyString("Model: ");
            int seats = InputHelper.ReadInt("Seats count (>=1): ", 1);
            double tank = InputHelper.ReadDouble("Fuel tank capacity (liters, >0): ", 0.0001);

            Console.Write("Do you want to enter advanced data? (y/n): ");
            string adv = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(adv) &&
                (adv.Equals("y", StringComparison.OrdinalIgnoreCase) ||
                 adv.Equals("yes", StringComparison.OrdinalIgnoreCase)))
            {
                decimal personnelCost = InputHelper.ReadDecimal("Personnel cost (>=0): ", 0);
                double fuelPerKmPerSeat = InputHelper.ReadDouble("Fuel consumption per km per seat (>0): ", 0.0001);
                double avgSpeed = InputHelper.ReadDouble("Average speed (km/h, >0): ", 0.0001);
                double minRunway = InputHelper.ReadDouble("Minimum runway length (m, >0): ", 0.0001);

                try
                {
                    var airplane = new Airplane(personnelCost, fuelPerKmPerSeat, avgSpeed, minRunway, seats, tank, manufacturer, model);
                    airplanes.Add(airplane);
                    Console.WriteLine("Airplane with full data added successfully.\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error creating airplane: {ex.Message}\n");
                }
            }
            else
            {
                try
                {
                    var airplane = new Airplane(seats, tank, manufacturer, model);
                    airplanes.Add(airplane);
                    Console.WriteLine("Airplane (basic data) added successfully.\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error creating airplane: {ex.Message}\n");
                }
            }
        }
    }
    public static void ListAirplanes(List<Airplane> airplanes)
    {
        Console.WriteLine("===== ALL AIRPLANES =====");
        if (airplanes.Count == 0)
        {
            Console.WriteLine("No airplanes available.");
            return;
        }

        foreach (var a in airplanes)
        {
            Console.WriteLine(a);
        }
    }

}
