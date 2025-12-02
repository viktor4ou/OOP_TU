namespace Airport.Models;

public sealed class Airplane
{
    private Guid _id;
    private AirplaneClass _airplaneClass;

    public Airplane(int seatsCount, double fuelTankCapacity, string manufacturer, string model)
    {
        Id = Guid.NewGuid();
        Class = new(seatsCount, fuelTankCapacity, manufacturer, model);
    }
    public Airplane(decimal personnelCost, double fuelConsumptionPerKmPerSeat, double averageSpeed, double minRunwayLength, int seatsCount, double fuelTankCapacity, string manufacturer, string model)
    {
        Id = Guid.NewGuid();
        Class = new(personnelCost, fuelConsumptionPerKmPerSeat, averageSpeed, minRunwayLength, seatsCount, fuelTankCapacity, manufacturer, model);
    }

    public Guid Id
    {
        get { return _id; }
        private set { _id = value; }
    }

    public AirplaneClass Class
    {
        get { return _airplaneClass; }
        private set { _airplaneClass = value; }
    }

    public override string ToString()
    {
        List<string> args = new();

        if (!string.IsNullOrWhiteSpace(Class.Manufacturer))
            args.Add($"Manufacturer: {Class.Manufacturer}");

        if (!string.IsNullOrWhiteSpace(Class.Model))
            args.Add($"Model: {Class.Model}");

        if (Class.SeatsCount != 0)
            args.Add($"Seats: {Class.SeatsCount}");

        if (Class.FuelTankCapacity != 0)
            args.Add($"FuelTankCapacity: {Class.FuelTankCapacity:F2}");

        if (Class.PersonnelCost != 0)
            args.Add($"PersonnelCost: {Class.PersonnelCost:F2}");

        if (Class.FuelConsumptionPerKmPerSeat != 0)
            args.Add($"FuelConsumption: {Class.FuelConsumptionPerKmPerSeat:F2}");

        if (Class.AverageSpeed != 0)
            args.Add($"AverageSpeed: {Class.AverageSpeed:F2}");

        if (Class.MinRunwayLength != 0)
            args.Add($"MinRunwayLength: {Class.MinRunwayLength:F2}");

        return string.Join(" | ", args);

    }
}
