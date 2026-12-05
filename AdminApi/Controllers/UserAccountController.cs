using Microsoft.AspNetCore.Mvc;
using AdminApi.DTOs;
using AdminApi.IServices;

namespace AdminApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserAccountController : ControllerBase
    {
        private readonly IUserAccountService _userService;

        public UserAccountController(IUserAccountService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult GetAllUsers()
        {
            return Ok(_userService.GetAllUsers());
        }

        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            var user = _userService.GetUserById(id);

            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }

        [HttpPost]
        public IActionResult AddUser(UserAccountDto user)
        {
            var newUser = _userService.AddUser(user);
            return CreatedAtAction(nameof(GetUserById),
                new { id = newUser.UserAccountId }, newUser);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, UserAccountDto user)
        {
            var result = _userService.UpdateUser(id, user);

            if (!result)
                return NotFound("User not found");

            return Ok("User updated successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var result = _userService.DeleteUser(id);

            if (!result)
                return NotFound("User not found");

            return Ok("User deleted successfully");
        }
    }
}