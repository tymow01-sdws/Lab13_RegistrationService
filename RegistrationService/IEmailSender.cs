namespace RegistrationService;

public interface IEmailSender
{
    void SendWelcomeEmail(string email);
}
