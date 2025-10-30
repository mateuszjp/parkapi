namespace Model.RequestResponse;

public class ParkResponse
{
    public string VehicleReg { get; set; } = string.Empty;
    public int SpaceNumber { get; set; }
    public DateTime TimeIn { get; set; }
}
