using System.ComponentModel.DataAnnotations;

namespace Repository;

public class ParkingRecord
{
    [Key]
    public int Id { get; set; }
    public int SpaceNumber { get; set; }
    public string? VehicleReg { get; set; } = string.Empty;
    public int? VehicleType { get; set; }
    public DateTime? TimeIn { get; set; }
}
