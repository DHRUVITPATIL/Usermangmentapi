using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers
{
    /// <summary>
    /// Controller for managing users — supports full CRUD operations.
    /// Authentication: Pass header  X-Api-Key: supersecretkey123
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        // ─────────────────────────────────────────────────────────────────────
        // GET /api/users
        // ─────────────────────────────────────────────────────────────────────
        /// <summary>Retrieve all users.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<UserResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(new { success = true, count = users.Count(), data = users });
        }

        // ─────────────────────────────────────────────────────────────────────
        // GET /api/users/{id}
        // ─────────────────────────────────────────────────────────────────────
        /// <summary>Retrieve a single user by ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest(new { success = false, message = "ID must be a positive integer." });

            var user = await _userService.GetUserByIdAsync(id);
            if (user is null)
                return NotFound(new { success = false, message = $"User with ID {id} not found." });

            return Ok(new { success = true, data = user });
        }

        // ─────────────────────────────────────────────────────────────────────
        // POST /api/users
        // ─────────────────────────────────────────────────────────────────────
        /// <summary>Create a new user.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] User user)
        {
            // Model validation is handled automatically via [ApiController] + data annotations
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value?.Errors.Any() == true)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    );
                return BadRequest(new { success = false, message = "Validation failed.", errors });
            }

            // Check duplicate email
            if (await _userService.EmailExistsAsync(user.Email))
                return Conflict(new { success = false, message = $"Email '{user.Email}' is already in use." });

            var created = await _userService.CreateUserAsync(user);
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                new { success = true, message = "User created successfully.", data = created });
        }

        // ─────────────────────────────────────────────────────────────────────
        // PUT /api/users/{id}
        // ─────────────────────────────────────────────────────────────────────
        /// <summary>Update an existing user (partial update — only provided fields are changed).</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
        {
            if (id <= 0)
                return BadRequest(new { success = false, message = "ID must be a positive integer." });

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value?.Errors.Any() == true)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    );
                return BadRequest(new { success = false, message = "Validation failed.", errors });
            }

            // Check email collision on update
            if (!string.IsNullOrWhiteSpace(dto.Email) && await _userService.EmailExistsAsync(dto.Email, excludeId: id))
                return Conflict(new { success = false, message = $"Email '{dto.Email}' is already in use by another user." });

            var updated = await _userService.UpdateUserAsync(id, dto);
            if (updated is null)
                return NotFound(new { success = false, message = $"User with ID {id} not found." });

            return Ok(new { success = true, message = "User updated successfully.", data = updated });
        }

        // ─────────────────────────────────────────────────────────────────────
        // DELETE /api/users/{id}
        // ─────────────────────────────────────────────────────────────────────
        /// <summary>Delete a user by ID.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest(new { success = false, message = "ID must be a positive integer." });

            var deleted = await _userService.DeleteUserAsync(id);
            if (!deleted)
                return NotFound(new { success = false, message = $"User with ID {id} not found." });

            return Ok(new { success = true, message = $"User with ID {id} deleted successfully." });
        }
    }
}
