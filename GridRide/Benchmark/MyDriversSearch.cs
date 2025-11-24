using BenchmarkDotNet.Attributes;
using GridRide;

namespace Benchmark;

[MemoryDiagnoser]
[RankColumn]
public class MyDriversSearch
{
    private readonly DriversSearch _driversSmallCard = new DriversSearch(Grid.GenerationDrivers(100, 100, 100).Drivers);
    private readonly DriversSearch _driversMiddleCard = new DriversSearch(Grid.GenerationDrivers(1000, 1000, 1000).Drivers);
    private readonly DriversSearch _driversLargeCard = new DriversSearch(Grid.GenerationDrivers(10000, 10000, 10000).Drivers);

    [Benchmark]
    public void FindNearestDriverInSmallCard() => _driversSmallCard.FindNearestDriver(_driversSmallCard.Drivers.ToList(), 0, _driversSmallCard.Drivers.Count - 1);
    
    [Benchmark]
    public void FindClosestDriverInSmallCard() => _driversSmallCard.FindClosestDriver();
    
    [Benchmark]
    public void FindImmediateDriverInSmallCard()=>_driversSmallCard.FindImmediateDriver();
    
    [Benchmark]
    public void FindNearestDriverInMiddleCard() => _driversMiddleCard.FindNearestDriver(_driversMiddleCard.Drivers.ToList(), 0, _driversMiddleCard.Drivers.Count - 1);
    
    [Benchmark]
    public void FindClosestDriverInMiddleCard() => _driversMiddleCard.FindClosestDriver();
    
    [Benchmark]
    public void FindImmediateDriverInMiddleCard() => _driversMiddleCard.FindImmediateDriver();
    
    [Benchmark]
    public void FindNearestDriverInLargeCard() => _driversLargeCard.FindNearestDriver(_driversLargeCard.Drivers.ToList(), 0, _driversLargeCard.Drivers.Count - 1);
    
    [Benchmark]
    public void FindClosestDriverInLargeCard() => _driversLargeCard.FindClosestDriver();
    
    [Benchmark]
    public void FindImmediateDriverInLargeCard() => _driversLargeCard.FindImmediateDriver();
}
