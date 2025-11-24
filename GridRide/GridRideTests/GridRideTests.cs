using GridRide;

namespace GridRideTests;

public class DriversSearchTests
{
    private Grid _grid;
    private DriversSearch _driverSearch;

    [SetUp]
    public void Setup()
    {
        _grid = new Grid(
            10,
            10,
            new Driver(1, 0, 1),
            new Driver(2, 1, 2),
            new Driver(3, 4, 3),
            new Driver(4, 5, 4),
            new Driver(5, 6, 5),
            new Driver(6, 1, 6),
            new Driver(7, 0, 7),
            new Driver(8, 2, 8),
            new Driver(9, 8, 9),
            new Driver(10, 9, 9)
            );

        _driverSearch = new DriversSearch(_grid.Drivers);
    }

    [Test]
    public void Add_Driver_In_Grid_Test()
    {
        //Arrange
        Driver driver = new Driver(11, 9, 1);

        //Act
        _grid.AddDriver(driver);

        //Assert
        Assert.That(_grid.Drivers.Count, Is.EqualTo(11));
        Assert.That(_grid.Drivers[11].ID, Is.EqualTo(11));
        Assert.That(_grid.Drivers[11].X, Is.EqualTo(9));
        Assert.That(_grid.Drivers[11].Y, Is.EqualTo(1));
    }

    [Test]
    public void Add_Driver_In_Grid_With_Incorrect_Parameters_Test()
    {
        //Act & Assert
        Assert.Throws<ArgumentException>(() => _grid.AddDriver(new Driver(-11, -9, -1)));
    }

    [Test]
    public void Check_Constructor_Work_In_Grid_Test()
    {
        //Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new Grid(-10, -10, new Driver(12, 9, 2)));
        Assert.Throws<ArgumentException>(() => new Grid(10, 10, new Driver(1, 9, 3), new Driver(1, 9, 0)));
        Assert.Throws<InvalidOperationException>(() => new Grid(10, 10, new Driver(1, 9, 3), new Driver(2, 9, 3)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Grid(10, 10, new Driver(1, 11, 11)));
    }

    [Test]
    public void GenerationDrivers_In_Grid_Test()
    {
        //Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => Grid.GenerationDrivers(-1, -1, 10));
        Assert.Throws<ArgumentException>(() => Grid.GenerationDrivers(1, 1, 15));
        Assert.Throws<ArgumentException>(() => Grid.GenerationDrivers(2, 2, -10));
    }

    [Test]
    public void GenerationDrivers_Unique_Test()
    {
        //Arrange
        var grid = Grid.GenerationDrivers(10, 10, 15);
        var ids = grid.Drivers.Keys;

        //Act
        int minId = ids.Min();
        int maxId = ids.Max();
        int countDrivers = ids.Count();

        //Assert
        Assert.That(ids, Is.Unique);
        Assert.That(minId, Is.EqualTo(1));
        Assert.That(maxId, Is.EqualTo(15));
        Assert.That(countDrivers, Is.EqualTo(15));
    }

    [Test]
    public void GenerationDrivers_All_Positions_In_Grid()
    {
        //Arrange
        var grid = Grid.GenerationDrivers(10, 10, 15);

        //Act & Assert
        foreach (var driver in grid.Drivers)
        {
            Assert.That(driver.Value.X >= 0, Is.True);
            Assert.That(driver.Value.Y >= 0, Is.True);
            Assert.That(driver.Value.X, Is.LessThan(10));
            Assert.That(driver.Value.Y, Is.LessThan(10));
        }
    }

    [Test]
    public void GenerationDrivers_Unique_Drivers_Positions_In_Grid()
    {
        //Arrange
        var grid = Grid.GenerationDrivers(10, 10, 10);

        //Act
        var positions = grid.Drivers.Values.Select(position => (position.X, position.Y)).ToList();
        var uniquePositions = positions.Distinct().ToList();

        //Assert
        Assert.That(positions.Count, Is.EqualTo(uniquePositions.Count));
    }

    [Test]
    public void All_Algorithms_DriversSearch()
    {
        //Arrange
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
        var drivers = new Dictionary<int, Driver> {
            { 1, new Driver(1, 0, 1) },
            { 12, new Driver(12, 1, 2) },
            { 15, new Driver(15, 1, 5) },
            { 5, new Driver(5, 1, 7) },
            { 7, new Driver(7, 2, 3) }
        };

        //Act
        var nearestAlgorithm = driversSearch.FindNearestDriver(grid.Drivers.ToList(), 0, grid.Drivers.Count - 1);
        var closestAlgorithm = driversSearch.FindClosestDriver();
        var immediateAlgorithm = driversSearch.FindImmediateDriver();

        //Assert
        Assert.That(nearestAlgorithm.Keys, Is.EqualTo(drivers.Keys));
        Assert.That(closestAlgorithm.Keys, Is.EqualTo(drivers.Keys));
        Assert.That(immediateAlgorithm.Keys, Is.EqualTo(drivers.Keys));
        foreach (var driver in drivers.Keys)
        {
            Assert.That(nearestAlgorithm[driver].X, Is.EqualTo(drivers[driver].X));
            Assert.That(nearestAlgorithm[driver].Y, Is.EqualTo(drivers[driver].Y));

            Assert.That(closestAlgorithm[driver].X, Is.EqualTo(drivers[driver].X));
            Assert.That(closestAlgorithm[driver].Y, Is.EqualTo(drivers[driver].Y));

            Assert.That(immediateAlgorithm[driver].X, Is.EqualTo(drivers[driver].X));
            Assert.That(immediateAlgorithm[driver].Y, Is.EqualTo(drivers[driver].Y));
        }
    }

    [Test]
    public void All_Algorithms_GenerationDrivers_DriversSearch()
    {
        //Arrange
        Grid grid = new Grid(10, 10);
        DriversSearch driversSearch = new DriversSearch(grid.Drivers);
        var drivers = new Dictionary<int, Driver> { };

        //Act
        var nearestAlgorithm = driversSearch.FindNearestDriver(grid.Drivers.ToList(), 0, grid.Drivers.Count - 1);
        var closestAlgorithm = driversSearch.FindClosestDriver();
        var immediateAlgorithm = driversSearch.FindImmediateDriver();

        //Assert
        Assert.That(nearestAlgorithm.Keys, Is.EqualTo(drivers.Keys));
        Assert.That(closestAlgorithm.Keys, Is.EqualTo(drivers.Keys));
        Assert.That(immediateAlgorithm.Keys, Is.EqualTo(drivers.Keys));
        foreach (var driver in drivers.Keys)
        {
            Assert.That(nearestAlgorithm[driver].X, Is.EqualTo(drivers[driver].X));
            Assert.That(nearestAlgorithm[driver].Y, Is.EqualTo(drivers[driver].Y));

            Assert.That(closestAlgorithm[driver].X, Is.EqualTo(drivers[driver].X));
            Assert.That(closestAlgorithm[driver].Y, Is.EqualTo(drivers[driver].Y));

            Assert.That(immediateAlgorithm[driver].X, Is.EqualTo(drivers[driver].X));
            Assert.That(immediateAlgorithm[driver].Y, Is.EqualTo(drivers[driver].Y));
        }
    }
}
