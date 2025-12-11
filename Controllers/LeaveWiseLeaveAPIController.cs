using Leave_Management_System.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Leave_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveWiseLeaveAPIController : ControllerBase
    {
        private readonly Leave_Management_SystemContext _context;

        public LeaveWiseLeaveAPIController(Leave_Management_SystemContext context)
        {
            _context = context;
        }

        // GET: api/LeaveWiseLeaveAPI
        #region Get
        [HttpGet]
        public IActionResult Get()
        {
            var leaveWiseLeaves = _context.LeaveTypewiseLeave.ToList();
            return Ok(leaveWiseLeaves);
        }
        #endregion

        // GET: api/LeaveWiseLeaveAPI/5
        #region GetByID
        [HttpGet("{id}")]
        public IActionResult GetByID(int id)
        {
            var leaveWiseLeave = _context.LeaveTypewiseLeave.Find(id);
            if (leaveWiseLeave == null)
                return NotFound();
            return Ok(leaveWiseLeave);
        }
        #endregion

        // DELETE: api/LeaveWiseLeaveAPI/5
        #region Delete
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var leaveWiseLeave = _context.LeaveTypewiseLeave.Find(id);
            if (leaveWiseLeave == null)
                return NotFound();
            _context.LeaveTypewiseLeave.Remove(leaveWiseLeave);
            _context.SaveChanges();
            return NoContent();
        }
        #endregion

        // POST: api/LeaveWiseLeaveAPI
        #region Insert
        [HttpPost]
        public IActionResult Insert(LeaveTypewiseLeave leaveWiseLeave)
        {
            _context.LeaveTypewiseLeave.Add(leaveWiseLeave);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetByID), new { id = leaveWiseLeave.Id }, leaveWiseLeave);
        }
        #endregion

        // PUT: api/LeaveWiseLeaveAPI/5
        #region Update
        [HttpPut("{id}")]
        public IActionResult Update(int id, LeaveTypewiseLeave leaveWiseLeave)
        {
            if (id != leaveWiseLeave.Id)
                return BadRequest();
            var existingLeaveWiseLeave = _context.LeaveTypewiseLeave.Find(id);
            if (existingLeaveWiseLeave == null)
                return NotFound();
            existingLeaveWiseLeave.LeaveId = leaveWiseLeave.LeaveId;
            existingLeaveWiseLeave.Year = leaveWiseLeave.Year;
            existingLeaveWiseLeave.Count = leaveWiseLeave.Count;
            _context.SaveChanges();
            return NoContent();
        }
        #endregion
    }
}
