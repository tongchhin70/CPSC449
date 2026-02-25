using EventManagement.Api.Models;
using EventManagement.Api.Repositories;

namespace EventManagement.Api.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public IEnumerable<User> GetUsers()
    {
        return _userRepository.GetAll();
    }

    public User? GetUserById(Guid id)
    {
        return _userRepository.GetById(id);
    }

    public User CreateUser(User request)
    {
        return _userRepository.Add(request);
    }
}