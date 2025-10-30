using Repository;

namespace BusinessLogic;

public class ChargeCalculator
{
    private readonly double smallCarFee = 0.1;
    private readonly double normalCarFee = 0.2;
    private readonly double largeCarFee = 0.4;

    public ChargeCalculator()
    {
    }

    public double Calculate(ParkingRecord carSpace, DateTime timeOut)
    {
        var charegeRate = carSpace.VehicleType == 1 ? smallCarFee : carSpace.VehicleType == 2 ? normalCarFee : largeCarFee;
        //start charning for every starting minute
        var timeSpan = Math.Ceiling((timeOut - carSpace.TimeIn).Value.TotalMinutes);
        var timeSpanflour = Math.Floor((timeOut - carSpace.TimeIn).Value.TotalMinutes);

        var adidtionalCharge = Math.Floor(timeSpanflour / 5);
        return Math.Round(timeSpan * charegeRate + adidtionalCharge, 2);
    }
}
