using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Stores;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("users")]
public class UsersController : ControllerBase
{
    private readonly UserStore _userStore;

    public UsersController(UserStore userStore)
    {
        _userStore = userStore;
    }

    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAllUsers()
    {
        return Ok(_userStore.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<User> GetUserById(int id)
    {
        var user = _userStore.GetById(id);
        if (user is null)
        {
            return NotFound(CreateNotFoundProblem(id, HttpContext.Request.Path));
        }

        return Ok(user);
    }

    [HttpPost]
    public ActionResult<User> CreateUser([FromBody] UserRequest request)
    {
        var createdUser = _userStore.Add(request.Name!, request.Email!, request.Age);
        return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id }, createdUser);
    }

    [HttpPut("{id:int}")]
    public ActionResult<User> UpdateUser(int id, [FromBody] UserRequest request)
    {
        var updatedUser = _userStore.Update(id, request.Name!, request.Email!, request.Age);
        if (updatedUser is null)
        {
            return NotFound(CreateNotFoundProblem(id, HttpContext.Request.Path));
        }

        return Ok(updatedUser);
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteUser(int id)
    {
        var deleted = _userStore.Delete(id);
        if (!deleted)
        {
            return NotFound(CreateNotFoundProblem(id, HttpContext.Request.Path));
        }

        return NoContent();
    }

    private static ProblemDetails CreateNotFoundProblem(int id, PathString path)
    {
        return new ProblemDetails
        {
            Title = "User not found",
            Status = StatusCodes.Status404NotFound,
            Detail = $"User with ID {id} was not found.",
            Instance = path,
            Type = "https://tools.ietf.org/html/rfc9110#section-15.5.5"
        };
    }
}
