using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripWebAPI.Models;
using TripWebAPI;

namespace TripWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationsController : ControllerBase
    {
        private readonly TripBmotMosheContext ctx;

        public LocationsController(TripBmotMosheContext context)
        {
            ctx = context;
        }

        //  קליטת מיקום מהמכשיר
        [HttpPost]
        public async Task<IActionResult> AddLocation([FromBody] RawLocationDTO dto)
        {
            try
            {
                var location = new Location
                {
                    EntityId = dto.ID,
                    LatDegrees = dto.Coordinates.Latitude.Degrees,
                    LatMinutes = dto.Coordinates.Latitude.Minutes,
                    LatSeconds = dto.Coordinates.Latitude.Seconds,
                    LongDegrees = dto.Coordinates.Longitude.Degrees,
                    LongMinutes = dto.Coordinates.Longitude.Minutes,
                    LongSeconds = dto.Coordinates.Longitude.Seconds,
                    RecordTime = dto.Time
                };

                ctx.Locations.Add(location);
                await ctx.SaveChangesAsync();

                return Ok();
            }
            catch
            {
                return StatusCode(500, "שגיאה בשמירת מיקום");
            }
        }

        //  שליפת מיקום אחרון לכל תלמידה
        [HttpGet("latest")]
        public async Task<List<LocationDTO>> GetLatestLocations()
        {
            var locations = await ctx.Locations.ToListAsync();

            var result = locations
                .GroupBy(l => l.EntityId)
                .Select(g => g.OrderByDescending(l => l.RecordTime).First())
                .Select(l => new LocationDTO
                {
                    UserId = l.EntityId,
                    Latitude = l.LatDegrees.Value + l.LatMinutes.Value / 60.0 + (double)l.LatSeconds.Value / 3600.0,
                    Longitude = l.LongDegrees.Value + l.LongMinutes.Value / 60.0 + (double)l.LongSeconds.Value / 3600.0,
                    Time = l.RecordTime
                })
                .ToList();

            return result;
        }

        [HttpPost("check-distance")]
        public async Task<IActionResult> CheckDistance([FromBody] string teacherId)
        {
            //  שליפת המורה
            var teacher = await ctx.Users
                .FirstOrDefaultAsync(u =>
                    u.UserId == teacherId &&
                    u.UserType == "Teacher");

            if (teacher == null)
                return BadRequest("מורה לא נמצא");

            // שליפת המיקום האחרון של המורה
            var teacherLocation = await ctx.Locations
                .Where(l => l.EntityId == teacherId)
                .OrderByDescending(l => l.RecordTime)
                .FirstOrDefaultAsync();

            if (teacherLocation == null)
                return BadRequest("אין מיקום למורה");

            double teacherLat =
                teacherLocation.LatDegrees.Value +
                teacherLocation.LatMinutes.Value / 60.0 +
                (double) teacherLocation.LatSeconds.Value / 3600.0;

            double teacherLon =
                teacherLocation.LongDegrees.Value +
                teacherLocation.LongMinutes.Value / 60.0 +
                (double) teacherLocation.LongSeconds.Value / 3600.0;

            //  שליפת המיקומים האחרונים של תלמידות באותה כיתה
            var students = await ctx.Locations
                .Where(l => ctx.Users.Any(u =>
                    u.UserId == l.EntityId &&
                    u.ClassNumber == teacher.ClassNumber &&
                    u.UserType == "Student"))
                .GroupBy(l => l.EntityId)
                .Select(g => g.OrderByDescending(x => x.RecordTime).First())
                .ToListAsync();

            var result = new List<object>();

            // חישוב מרחקים
            foreach (var s in students)
            {
                double lat =
                    s.LatDegrees.Value +
                    s.LatMinutes.Value / 60.0 +
                    (double) s.LatSeconds.Value / 3600.0;

                double lon =
                    s.LongDegrees.Value +
                    s.LongMinutes.Value / 60.0 +
                    (double) s.LongSeconds.Value / 3600.0;

                double distance = GeoHelper.GetDistance(
                    teacherLat,
                    teacherLon,
                    lat,
                    lon
                );

                if (distance > 3)
                {
                    result.Add(new
                    {
                        UserId = s.EntityId,
                        DistanceKm = distance
                    });
                }
            }

            return Ok(result);
        }
    }
}