
namespace GridRide;

public class Driver
{
    private HashSet<int> _ids = [];
    public int ID { get; }
    public int X { get; }
    public int Y { get; }

    public Driver(int id, int x, int y)
    {
        if (id <= 0)
            throw new ArgumentException("The id must be greater than zero");

        if (_ids.Contains(id))
            throw new ArgumentException("This id is already occupied");

        if (x < 0 || y < 0)
            throw new ArgumentException("Coordinates cannot be negative");

        ID = id;
        X = x;
        Y = y;
    }

    public override string ToString() => $"Driver id:{ID}, location coordinates:{X}, {Y}";
}
