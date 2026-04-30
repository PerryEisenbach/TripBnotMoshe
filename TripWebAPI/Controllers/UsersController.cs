using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripWebAPI.Models;

namespace TripAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly TripBmotMosheContext ctx;
        private readonly Converters conv = new Converters();

        public UsersController(TripBmotMosheContext context)
        {
            ctx = context;
        }

        // ( כל המשתמשים (רק אם זה מורה
        [HttpGet("{teacherId}")]
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetAll(string teacherId)
        {
            try
            {
                var teacher = await ctx.Users
                    .FirstOrDefaultAsync(u => u.UserId == teacherId && u.UserType == "Teacher");

                if (teacher == null)
                    return BadRequest("תעודת זהות אינה שייכת למורה");

                var users = await ctx.Users.ToListAsync();

                return Ok(conv.Convert(users));
            }
            catch
            {
                return StatusCode(500, "שגיאה בשרת");
            }
        }

        //  תלמידות של מורה
        [HttpGet("students/{teacherId}")]
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetStudents(string teacherId)
        {
            try
            {
                var teacher = await ctx.Users
                    .FirstOrDefaultAsync(u => u.UserId == teacherId && u.UserType == "Teacher");

                if (teacher == null)
                    return BadRequest("תעודת זהות אינה שייכת למורה");

                var students = await ctx.Users
                    .Where(u => u.ClassNumber == teacher.ClassNumber &&
                                u.UserType == "Student")
                    .ToListAsync();

                return Ok(conv.Convert(students));
            }
            catch
            {
                return StatusCode(500, "שגיאה בשרת");
            }
        }

        //  הוספת משתמש
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] UserDTO user)
        {
            // data annotations validation
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var exists = await ctx.Users
                .AnyAsync(u => u.UserId == user.UserId);

            if (exists)
                return Conflict("משתמש כבר קיים");

            try
            {
                ctx.Users.Add(conv.Convert(user));
                await ctx.SaveChangesAsync();

                return Ok();
            }
            catch
            {
                return StatusCode(500, "שגיאה בהוספה");
            }
        }
    }
}