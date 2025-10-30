using BusinessLogic;
using Microsoft.AspNetCore.Mvc;
using Model.RequestResponse;
using Repository;

namespace ParkApi.Controllers;

[ApiController]
[Route("parking")]
public class ParkingController : ControllerBase
{
    private readonly int TotalSpaces = 100;
    private readonly ParkingContext _context;

    public ParkingController(ParkingContext context)
    {
        _context = context;
        if (_context.ParkingRecords.Count() == 0)
            Setup.SetupDB(_context, TotalSpaces);
    }

    [HttpPost]
    public ActionResult<ParkResponse> ParkVehicle([FromBody] ParkRequest request)
    {
        if (!(request.VehicleType == 1 || request.VehicleType == 2 || request.VehicleType == 3))
            return StatusCode(404, "Not valid Car type.");

        var ocipiedSpace = _context.ParkingRecords.FirstOrDefault(s => s.VehicleReg == null);
        if (ocipiedSpace == null)
            return StatusCode(404, "No available parking spaces.");
        var alreadyParked = _context.ParkingRecords.Any(s => s.VehicleReg == request.VehicleReg);
        if (alreadyParked)
            return StatusCode(404, $"Car {request.VehicleReg} alredy parked.");

        var updatedRecord = AddNewRecord(request, ocipiedSpace);

        return Ok(new ParkResponse
        {
            VehicleReg = updatedRecord.VehicleReg,
            SpaceNumber = updatedRecord.SpaceNumber,
            TimeIn = updatedRecord.TimeIn.Value
        });
    }


    [HttpGet]
    public ActionResult<ParkingStatusResponse> GetStatus()
    {
        var occupied = _context.ParkingRecords.Count(s => s.VehicleReg != null);
        var available = TotalSpaces - occupied;

        return Ok(new ParkingStatusResponse
        {
            AvailableSpaces = available,
            OccupiedSpaces = occupied
        });
    }

    [HttpPost("exit")]
    public ActionResult<ExitResponse> ExitVehicle([FromBody] ExitRequest request)
    {
        var space = _context.ParkingRecords.FirstOrDefault(s => s.VehicleReg == request.VehicleReg);
        if (space == null || space.TimeIn == null)
            return NotFound("Car not found.");

        var timeOut = DateTime.UtcNow;
        var calculator = new ChargeCalculator();
        var charge = calculator.Calculate(space, timeOut);

        var response = new ExitResponse
        {
            VehicleReg = space.VehicleReg!,
            TimeIn = space.TimeIn.Value,
            TimeOut = timeOut,
            VehicleCharge = charge
        };
        FreeParkSpace(space);

        return Ok(response);
    }

    private ParkingRecord AddNewRecord(ParkRequest request, ParkingRecord? ocipiedSpace)
    {
        ocipiedSpace.VehicleReg = request.VehicleReg;
        ocipiedSpace.TimeIn = DateTime.UtcNow;
        ocipiedSpace.VehicleType = request.VehicleType;

        _context.SaveChanges();

        return ocipiedSpace;
    }
    private void FreeParkSpace(ParkingRecord? space)
    {
        space.VehicleReg = null;
        space.VehicleType = null;
        space.TimeIn = null;
        _context.SaveChanges();
    }
}
