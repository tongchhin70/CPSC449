using EventManagement.Api.Models;

namespace EventManagement.Api.Services;

public interface IRegistrationServices
{
    IEnumerable<Registration> GetRegistrations();
    Registration? GetRegistrationById(Guid id);
    Registration CreateRegistration(Registration request);
    Registration? CreateRegistrationForEvent(Guid eventId, Registration request);
}
