using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        // In-memory list to store users (for testing purposes)
        private static List<User> Users = new List<User>
        {
            new User { Id = 1, FirstName = "Alice", LastName = "Smith", Email = "alice@example.com", Role = "HR" },
            new User { Id = 2, FirstName = "Bob", LastName = "Johnson", Email = "bob@example.com", Role = "IT" }
        };

        // GET: api/users
        [HttpGet]
        public ActionResult<List<User>> GetUsers() => Users;

        // GET: api/users/{id}
        [HttpGet("{id}")]
        public ActionResult<User> GetUser(int id)
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            return user == null ? NotFound(new { message = $"User with ID {id} not found." }) : user;
        }

        // POST: api/users
        [HttpPost]
        public ActionResult<User> CreateUser([FromBody] User user)
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(user.FirstName))
                return BadRequest(new { message = "First name is required." });

            if (string.IsNullOrWhiteSpace(user.LastName))
                return BadRequest(new { message = "Last name is required." });

            if (string.IsNullOrWhiteSpace(user.Email) || !new EmailAddressAttribute().IsValid(user.Email))
                return BadRequest(new { message = "A valid email address is required." });

            if (string.IsNullOrWhiteSpace(user.Role))
                return BadRequest(new { message = "Role is required." });

            // Assign new ID
            user.Id = Users.Count > 0 ? Users.Max(u => u.Id) + 1 : 1;
            Users.Add(user);

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }

        // PUT: api/users/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound(new { message = $"User with ID {id} not found." });

            // Input validation
            if (string.IsNullOrWhiteSpace(updatedUser.FirstName))
                return BadRequest(new { message = "First name is required." });

            if (string.IsNullOrWhiteSpace(updatedUser.LastName))
                return BadRequest(new { message = "Last name is required." });

            if (string.IsNullOrWhiteSpace(updatedUser.Email) || !new EmailAddressAttribute().IsValid(updatedUser.Email))
                return BadRequest(new { message = "A valid email address is required." });

            if (string.IsNullOrWhiteSpace(updatedUser.Role))
                return BadRequest(new { message = "Role is required." });

            // Update user
            user.FirstName = updatedUser.FirstName;
            user.LastName = updatedUser.LastName;
            user.Email = updatedUser.Email;
            user.Role = updatedUser.Role;

            return NoContent();
        }

        // DELETE: api/users/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound(new { message = $"User with ID {id} not found." });

            Users.Remove(user);
            return NoContent();
        }
    }
}
