using Microsoft.Extensions.Time.Testing;
using Repository;

namespace BusinessLogic.Test;

[TestFixture]
public class BasicTests
{
    [Test]
    public void BasicTest1()
    {
        // Arrange
        var fakeTimeProvider = new FakeTimeProvider();
        fakeTimeProvider.SetUtcNow(new DateTimeOffset(new DateTime(2025, 10, 30, 10, 21, 0)));

        var chargeCalculator = new ChargeCalculator();
        var parkingRecord = new ParkingRecord()
        {
            Id = 1,
            SpaceNumber = 1,
            TimeIn = new DateTime(2025, 10, 30, 10, 10, 0),
            VehicleReg = "1 ABC",
            VehicleType = 1
        };


        // Act
        var chargeFee = chargeCalculator.Calculate(parkingRecord, fakeTimeProvider.GetLocalNow().DateTime);

        // Assert
        Assert.That(chargeFee, Is.EqualTo(3.1));
    }

    [Test]
    public void BasicTest2()
    {
        // Arrange
        var fakeTimeProvider = new FakeTimeProvider();
        fakeTimeProvider.SetUtcNow(new DateTimeOffset(new DateTime(2025, 10, 30, 10, 21, 0)));

        var chargeCalculator = new ChargeCalculator();
        var parkingRecord = new ParkingRecord()
        {
            Id = 1,
            SpaceNumber = 1,
            TimeIn = new DateTime(2025, 10, 30, 10, 10, 0),
            VehicleReg = "2 ABC",
            VehicleType = 2
        };


        // Act
        var chargeFee = chargeCalculator.Calculate(parkingRecord, fakeTimeProvider.GetLocalNow().DateTime);

        // Assert
        Assert.That(chargeFee, Is.EqualTo(4.2));
    }

    [Test]
    public void BasicTest3()
    {
        // Arrange
        var fakeTimeProvider = new FakeTimeProvider();
        fakeTimeProvider.SetUtcNow(new DateTimeOffset(new DateTime(2025, 10, 30, 10, 21, 0)));

        var chargeCalculator = new ChargeCalculator();
        var parkingRecord = new ParkingRecord()
        {
            Id = 1,
            SpaceNumber = 1,
            TimeIn = new DateTime(2025, 10, 30, 10, 10, 0),
            VehicleReg = "123 ABC",
            VehicleType = 3
        };


        // Act
        var chargeFee = chargeCalculator.Calculate(parkingRecord, fakeTimeProvider.GetLocalNow().DateTime);

        // Assert
        Assert.That(chargeFee, Is.EqualTo(6.4));
    }
}