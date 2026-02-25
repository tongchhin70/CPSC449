using Microsoft.AspNetCore.Mvc;
using EventManagement.Api.Models;
using EventManagement.Api.Services;

namespace EventManagement.Api.Controllers;

[ApiController]
[Route("api/registrations")]
public class RegistrationController : ControllerBase
{
    private readonly IRegistrationServices _registrationServices;

    public RegistrationController(IRegistrationServices registrationServices)
    {
        _registrationServices = registrationServices;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Registration>> GetRegistrations()
    {
        var registrations = _registrationServices.GetRegistrations();
        return Ok(registrations);
    }

    [HttpGet("{id:guid}")]
    public ActionResult<Registration> GetRegistrationById(Guid id)
    {
        var registration = _registrationServices.GetRegistrationById(id);
        if (registration is null)
        {
            return NotFound();
        }

        return Ok(registration);
    }

    [HttpPost]
    public ActionResult<Registration> CreateRegistration([FromBody] Registration input)
    {
        if (input.EventId == Guid.Empty || input.UserId == Guid.Empty)
        {
            return BadRequest("EventId and UserId are required.");
        }

        var created = _registrationServices.CreateRegistration(input);
        return CreatedAtAction(nameof(GetRegistrationById), new { id = created.Id }, created);
    }

    [HttpPost("/api/events/{id:guid}/registrations")]
    public ActionResult<Registration> CreateRegistrationForEvent(Guid id, [FromBody] Registration input)
    {
        if (input.UserId == Guid.Empty)
        {
            return BadRequest("UserId is required.");
        }

        var created = _registrationServices.CreateRegistrationForEvent(id, input);
        if (created is null)
        {
            return NotFound();
        }

        return CreatedAtAction(nameof(GetRegistrationById), new { id = created.Id }, created);
    }
}
