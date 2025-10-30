namespace Repository;

public static class Setup
{
    public static void SetupDB(ParkingContext context, int spaces)
    {
        for (int i = 1; i <= spaces; i++)
        {
            context.ParkingRecords.Add(new ParkingRecord() { SpaceNumber = i, VehicleReg = null, TimeIn = null, VehicleType = null });
        }
        context.SaveChanges();
    }
}
