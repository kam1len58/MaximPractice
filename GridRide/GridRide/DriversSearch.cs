
namespace GridRide;

public class DriversSearch
{
    private List<Grid> _grids = [];
    public Dictionary<int, Driver> Drivers { get; }

    public DriversSearch(Dictionary<int, Driver> drivers)
    {
        Drivers = drivers;
    }

    public Dictionary<int, Driver> FindNearestDriver(List<KeyValuePair<int, Driver>> drivers, int minIndex, int maxIndex)
    {
        if (minIndex >= maxIndex)
            return drivers.Take(5).ToDictionary(); ;
        int pivot = Patrition(drivers, minIndex, maxIndex);
        FindNearestDriver(drivers, minIndex, pivot - 1);
        FindNearestDriver(drivers, pivot + 1, maxIndex);
        return drivers.Take(5).ToDictionary();
    }

    private int Patrition(List<KeyValuePair<int, Driver>> drivers, int minIndex, int maxIndex)
    {
        int pivot = minIndex - 1;
        for (int i = minIndex; i < maxIndex; i++)
        {
            if (drivers[i].Value.X < drivers[maxIndex].Value.X)
            {
                pivot++;
                Swap(drivers, i, pivot);
            }
            else if (drivers[i].Value.X == drivers[maxIndex].Value.X && drivers[i].Value.Y < drivers[maxIndex].Value.Y)
            {
                pivot++;
                Swap(drivers, i, pivot);
            }
        }
        pivot++;
        Swap(drivers, pivot, maxIndex);
        return pivot;
    }

    private void Swap(List<KeyValuePair<int, Driver>> drivers, int x, int y)
    {
        var temp = drivers[x];
        drivers[x] = drivers[y];
        drivers[y] = temp;
    }

    public Dictionary<int, Driver> FindClosestDriver()
    {
        var drivers = Drivers.ToList();
        for (int i = 0; i < drivers.Count - 1; i++)
        {
            int minItem = i;
            for (int j = i + 1; j < drivers.Count; j++)
            {
                if (drivers[j].Value.X < drivers[minItem].Value.X)
                {
                    minItem = j;
                }
                else if (drivers[j].Value.X == drivers[minItem].Value.X && drivers[j].Value.Y < drivers[minItem].Value.Y)
                {
                    minItem = j;
                }
            }
            (drivers[i], drivers[minItem]) = (drivers[minItem], drivers[i]);
        }

        return drivers.Take(5).ToDictionary();
    }

    public Dictionary<int, Driver> FindImmediateDriver()
    {
        var drivers = Drivers.ToList();
        int left = 0;
        int right = drivers.Count - 1;
        while (left < right)
        {
            for (int i = left; i < right; i++)
            {
                if (drivers[i].Value.X > drivers[i + 1].Value.X)
                {
                    (drivers[i], drivers[i + 1]) = (drivers[i + 1], drivers[i]);
                }
                else if (drivers[i].Value.X == drivers[i + 1].Value.X && drivers[i].Value.Y > drivers[i + 1].Value.Y)
                {
                    (drivers[i], drivers[i + 1]) = (drivers[i + 1], drivers[i]);
                }
            }
            right--;

            for (int j = right; j > left; j--)
            {
                if (drivers[j - 1].Value.X > drivers[j].Value.X)
                {
                    (drivers[j - 1], drivers[j]) = (drivers[j], drivers[j - 1]);
                }
                else if (drivers[j].Value.X == drivers[j - 1].Value.X && drivers[j - 1].Value.Y > drivers[j].Value.Y)
                {
                    (drivers[j - 1], drivers[j]) = (drivers[j], drivers[j - 1]);
                }
            }
            left++;
        }

        return drivers.Take(5).ToDictionary();
    }
}
