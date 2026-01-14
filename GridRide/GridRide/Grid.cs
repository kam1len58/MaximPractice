

namespace GridRide;

public class Grid
{
    private readonly Dictionary<int, Driver> _drivers = [];

    private HashSet<(int, int)> _positions = [];
    public int N { get; }
    public int M { get; }
    public IReadOnlyDictionary<int, Driver> Drivers => _drivers;

    public Grid(int n, int m, params Driver[] drivers)
    {
        if (n < 0 || m < 0)
            throw new ArgumentOutOfRangeException("The grid's parameters can't be negative");

        N = n;
        M = m;

        foreach (var driver in drivers)
        {
            if (driver.X >= 0 && driver.X < N && driver.Y >= 0 && driver.Y < M)
            {
                if (_positions.Contains((driver.X, driver.Y)))
                    throw new InvalidOperationException();

                _drivers[driver.ID] = driver;
                _positions.Add((driver.X, driver.Y));
            }
                
            else
                throw new ArgumentOutOfRangeException("The driver can't leave the grid");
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

    public override string ToString() => $"Width grid-{N}, height grid-{M}";
}
