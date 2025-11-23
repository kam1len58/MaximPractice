

namespace GridRide;

public class Grid
{
    private readonly Dictionary<int, Driver> _drivers = [];

    private HashSet<(int, int)> _positions = [];
    private HashSet<int> _ids = [];
    public int N { get; }
    public int M { get; }
    public Dictionary<int, Driver> Drivers => _drivers;

    public Grid(int n, int m, params Driver[] drivers)
    {
        if (n < 0 || m < 0)
            throw new ArgumentOutOfRangeException("The grid's parameters can't be negative.");

        N = n;
        M = m;

        foreach (var driver in drivers)
        {
            if (_ids.Contains(driver.ID))
                throw new ArgumentException("This id is already occupied");

            if (driver.X >= 0 && driver.X < N && driver.Y >= 0 && driver.Y < M)
            {
                if (_positions.Contains((driver.X, driver.Y)))
                    throw new InvalidOperationException("Drivers can't be in the same square.");

                _drivers[driver.ID] = driver;
                _positions.Add((driver.X, driver.Y));
                _ids.Add(driver.ID);
            }

            else
                throw new ArgumentOutOfRangeException("The driver can't leave the grid.");
        }
    }

    public void AddDriver(params Driver[] drivers)
    {
        foreach (var driver in drivers)
        {
            if (driver == null)
                throw new ArgumentNullException(nameof(driver));
            else
            {
                if (driver.X >= 0 && driver.X < N && driver.Y >= 0 && driver.Y < M)
                    _drivers[driver.ID] = driver;
            }
        }
    }

    public static Grid GenerationDrivers(int width, int height, int countDrivers)
    {
        if (width < 0 || height < 0)
            throw new ArgumentOutOfRangeException("Grid dimensions cannot be negative");

        if (countDrivers < 0 || countDrivers > width * height)
            throw new ArgumentException("The number of drivers cannot be negative and is larger than the map area");

        var random = new Random();
        var positions = new List<(int,int)>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                positions.Add((x, y));
            }
        }


        for (int i = positions.Count - 1; i >= 0; i--)
        {
            int j = random.Next(0, i + 1);
            (positions[i], positions[j]) = (positions[j], positions[i]);
        }

        var drivers = new Driver[countDrivers];
        for (int i = 0; i < countDrivers; i++)
        {
            drivers[i] = new Driver(i + 1, positions[i].Item1, positions[i].Item2);
        }

        return new Grid(width, height, drivers);
    }

    public override string ToString() => $"Width grid-{N}, height grid-{M}";
}
