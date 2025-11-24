
namespace GridRide;

class Program
{
    static void Main(string[] args)
    {        
        DriversSearch driversSearch = new DriversSearch(Grid.GenerationDrivers(5, 5, 10).Drivers);
        var result = driversSearch.FindNearestDriver(driversSearch.Drivers.ToList(), 0,driversSearch.Drivers.Count-1);
        foreach(var item in result)
        {
            Console.WriteLine(item);
        }
    }
}
