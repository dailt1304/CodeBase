using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vivu.Application.UseCases.Users.Commands.CreateUser;
using Vivu.Application.UseCases.Users.Queries.GetAllUsers;
using Vivu.Application.UseCases.Users.Queries.GetUserById;
using Vivu.Domain.Entities;

namespace Vivu.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ApiControllerBase
    {
        [HttpPost]
        [Authorize(Roles = Role.Names.Admin)]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command)
        {
            var result = await Mediator.Send(command);

            if (result.IsSuccess)
            {
                return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result);
            }

            return BadRequest(result);
        }

        [HttpGet]
        [Authorize(Roles = $"{Role.Names.Admin},{Role.Names.Moderator}")]
        public async Task<IActionResult> GetAll()
        {
            var result = await Mediator.Send(new GetAllUsersQuery());
            return HandleResult(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var result = await Mediator.Send(new GetUserByIdQuery { UserId = id });
            return HandleResult(result);
        }
    }
}