namespace Airport.Models;

public static class AirplaneRepository
{
    private const string FilePath = "../../../airplanes.txt";

    public static void SaveToFile(List<Airplane> airplanes)
    {
        var lines = new List<string>();

        foreach (var plane in airplanes)
        {
            var planeClass = plane.Class;

            string line = string.Join("|",
                plane.Id.ToString(),
                planeClass.PersonnelCost,
                planeClass.FuelConsumptionPerKmPerSeat,
                planeClass.AverageSpeed,
                planeClass.MinRunwayLength,
                planeClass.SeatsCount,
                planeClass.FuelTankCapacity,
                planeClass.Manufacturer,
                planeClass.Model
            );

            lines.Add(line);
        }

        File.WriteAllLines(FilePath, lines);
    }
}
