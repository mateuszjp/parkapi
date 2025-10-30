using Microsoft.EntityFrameworkCore;

namespace Repository;

public class ParkingContext : DbContext
{
    public ParkingContext(DbContextOptions<ParkingContext> options) : base(options) { }

    public DbSet<ParkingRecord> ParkingRecords => Set<ParkingRecord>();
}
