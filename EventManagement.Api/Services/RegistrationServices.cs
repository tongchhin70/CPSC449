using EventManagement.Api.Models;
using EventManagement.Api.Repositories;

namespace EventManagement.Api.Services;

public class RegistrationServices : IRegistrationServices
{
    private readonly IRegistrationRepository _registrationRepository;
    private readonly IEventRepository _eventRepository;

    public RegistrationServices(IRegistrationRepository registrationRepository, IEventRepository eventRepository)
    {
        _registrationRepository = registrationRepository;
        _eventRepository = eventRepository;
    }

    public IEnumerable<Registration> GetRegistrations()
    {
        return _registrationRepository.GetAll();
    }

    public Registration? GetRegistrationById(Guid id)
    {
        return _registrationRepository.GetById(id);
    }

    public Registration CreateRegistration(Registration request)
    {
        return _registrationRepository.Add(request);
    }

    public Registration? CreateRegistrationForEvent(Guid eventId, Registration request)
    {
        var ev = _eventRepository.GetById(eventId);
        if (ev is null)
        {
            return null;
        }

        var registration = new Registration
        {
            Id = Guid.NewGuid(),
            EventId = eventId,
            UserId = request.UserId,
            RegisteredAt = request.RegisteredAt == default ? DateTime.UtcNow : request.RegisteredAt,
            Status = string.IsNullOrWhiteSpace(request.Status) ? "Registered" : request.Status
        };

        return _registrationRepository.Add(registration);
    }
}
