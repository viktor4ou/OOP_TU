namespace Airport.Models;

public sealed class AirplaneClass
{
    private string _model;
    private string _manufacturer;
    private int _seatsCount;
    private double _fuelTankCapacity;
    private double _minRunwayLength;
    private double _averageSpeed;
    private double _fuelConsumptionPerKmPerSeat;
    private decimal _personnelCost;

    public AirplaneClass(int seatsCount, double fuelTankCapacity, string manufacturer, string model)
    {
        SeatsCount = seatsCount;
        FuelTankCapacity = fuelTankCapacity;
        Manufacturer = manufacturer;
        Model = model;
    }

    public AirplaneClass(decimal personnelCost, double fuelConsumptionPerKmPerSeat, double averageSpeed, double minRunwayLength, int seatsCount, double fuelTankCapacity, string manufacturer, string model)
    {
        PersonnelCost = personnelCost;
        FuelConsumptionPerKmPerSeat = fuelConsumptionPerKmPerSeat;
        AverageSpeed = averageSpeed;
        MinRunwayLength = minRunwayLength;
        SeatsCount = seatsCount;
        FuelTankCapacity = fuelTankCapacity;
        Manufacturer = manufacturer;
        Model = model;
    }

    public decimal PersonnelCost
    {
        get => _personnelCost;
        private set
        {
            if (value < 0)
                throw new ArgumentException("PersonnelCost cannot be negative.");
            _personnelCost = value;
        }
    }

    public double FuelConsumptionPerKmPerSeat
    {
        get => _fuelConsumptionPerKmPerSeat;
        private set
        {
            if (value <= 0)
                throw new ArgumentException("FuelConsumptionPerKmPerSeat must be greater than zero.");
            _fuelConsumptionPerKmPerSeat = value;
        }
    }

    public double AverageSpeed
    {
        get => _averageSpeed;
        private set
        {
            if (value <= 0)
                throw new ArgumentException("AverageSpeed must be greater than zero.");
            _averageSpeed = value;
        }
    }

    public double MinRunwayLength
    {
        get => _minRunwayLength;
        private set
        {
            if (value <= 0)
                throw new ArgumentException("MinRunwayLength must be greater than zero.");
            _minRunwayLength = value;
        }
    }

    public int SeatsCount
    {
        get => _seatsCount;
        private set
        {
            if (value <= 0)
                throw new ArgumentException("SeatsCount must be greater than zero.");
            _seatsCount = value;
        }
    }

    public double FuelTankCapacity
    {
        get => _fuelTankCapacity;
        private set
        {
            if (value <= 0)
                throw new ArgumentException("FuelTankCapacity must be greater than zero.");
            _fuelTankCapacity = value;
        }
    }

    public string Manufacturer
    {
        get => _manufacturer;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentNullException(nameof(Manufacturer), "Manufacturer cannot be null or empty.");
            _manufacturer = value;
        }
    }

    public string Model
    {
        get => _model;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentNullException(nameof(Model), "Model cannot be null or empty.");
            _model = value;
        }
    }

}
