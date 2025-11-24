
namespace GridRide;

class Program
{
    static void Main(string[] args)
    {
        Grid grid = new Grid(10, 10,
            new Driver(1, 0, 1),
            new Driver(2, 9, 5),
            new Driver(3, 3, 8),
            new Driver(4, 4, 1),
            new Driver(5, 1, 7),
            new Driver(6, 6, 1),
            new Driver(7, 2, 3),
            new Driver(8, 8, 2),
            new Driver(9, 8, 0),
            new Driver(10, 7, 4),
            new Driver(11, 8, 1),
            new Driver(12, 1, 2),
            new Driver(13, 3, 7),
            new Driver(14, 4, 5),
            new Driver(15, 1, 5)
        );
        DriversSearch driversSearch = new DriversSearch(grid.Drivers);
        var result = driversSearch.FindNearestDriver(driversSearch.Drivers.ToList(), 0, driversSearch.Drivers.Count - 1);
        var resultClosest = driversSearch.FindClosestDriver();
        var resultImmediate = driversSearch.FindImmediateDriver();
        foreach (var item in result)
        {
            Console.WriteLine(item);
        }
        Console.WriteLine();
        foreach (var item in resultClosest)
        {
            Console.WriteLine(item);
        }
        Console.WriteLine();
        foreach (var item in resultImmediate)
        {
            Console.WriteLine(item);
        }
    }
}
