namespace RegistrationService;

public interface IUserRepository
{
    bool Exists(string email);
    void Add(User user);
}
