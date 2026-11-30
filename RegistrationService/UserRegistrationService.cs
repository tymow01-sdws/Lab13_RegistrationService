namespace RegistrationService;

public class UserRegistrationService
{
    private readonly IUserRepository _userRepository;
    private readonly IEmailSender _emailSender;

    // Dependencies are injected through the constructor (Dependency Injection).
    public UserRegistrationService(IUserRepository userRepository, IEmailSender emailSender)
    {
        _userRepository = userRepository;
        _emailSender = emailSender;
    }

    public bool Register(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
            return false;

        if (_userRepository.Exists(email))
            return false;

        _userRepository.Add(new User { Name = name, Email = email });

        try
        {
            _emailSender.SendWelcomeEmail(email);
            return true;
        }
        catch
        {
            // Registration is not crashed if the external email service fails.
            return false;
        }
    }
}
