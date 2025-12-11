using Leave_Management_System.Models;
using Microsoft.AspNetCore.Mvc;

namespace Leave_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveAPIController : ControllerBase
    {
        private readonly Leave_Management_SystemContext _context;

        public LeaveAPIController(Leave_Management_SystemContext context)
        {
            _context = context;
        }

        // GET: api/LeaveAPI
        #region GetAllLeaves
        [HttpGet]
        public IActionResult GetAllLeaves()
        {
            var allLeaves = _context.LeaveTable.ToList();
            return Ok(allLeaves);
        }
        #endregion

        // GET: api/LeaveAPI/5
        #region GetLeaveById
        [HttpGet("{id}")]
        public IActionResult GetLeaveById(int id)
        {
            var leave = _context.LeaveTable.Find(id);
            if (leave == null)
                return NotFound();

            return Ok(leave);
        }
        #endregion

        // DELETE: api/LeaveAPI/5
        #region DeleteLeaveById
        [HttpDelete("{id}")]
        public IActionResult DeleteLeaveById(int id)
        {
            var leave = _context.LeaveTable.Find(id);
            if (leave == null)
                return NotFound();

            _context.LeaveTable.Remove(leave);
            _context.SaveChanges();
            return NoContent();
        }
        #endregion

        // POST: api/LeaveAPI
        #region InsertLeave 
        [HttpPost]
        public IActionResult InsertLeave(LeaveTable leave)
        {
            _context.LeaveTable.Add(leave);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetLeaveById), new { id = leave.LeaveId }, leave);
        }
        #endregion

        // PUT: api/LeaveAPI/5
        #region UpdateLeave
        [HttpPut("{id}")]
        public IActionResult UpdateLeave(int id, LeaveTable leave)
        {
            if (id != leave.LeaveId)
                return BadRequest("LeaveId mismatch");

            var existingLeave = _context.LeaveTable.Find(id);
            if (existingLeave == null)
                return NotFound();

            existingLeave.Name = leave.Name;
            existingLeave.Remarks = leave.Remarks;

            _context.SaveChanges();
            return NoContent();
        }
        #endregion
    }
}
