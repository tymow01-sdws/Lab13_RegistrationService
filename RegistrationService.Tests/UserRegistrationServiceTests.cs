using Moq;
using NUnit.Framework;
using RegistrationService;

namespace RegistrationService.Tests;

[TestFixture]
[Category("Regression")]
public class UserRegistrationServiceTests
{
    [Test]
    [Category("Smoke")]
    public void Register_NewUser_ReturnsTrue()
    {
        // Stub: заранее задаем ответ репозитория.
        var repository = new Mock<IUserRepository>();
        repository.Setup(r => r.Exists("a@test.com")).Returns(false);
        var email = new Mock<IEmailSender>();
        var service = new UserRegistrationService(repository.Object, email.Object);

        var result = service.Register("Ayan", "a@test.com");

        Assert.That(result, Is.True);
        repository.Verify(r => r.Add(It.Is<User>(u => u.Email == "a@test.com")), Times.Once);
        email.Verify(e => e.SendWelcomeEmail("a@test.com"), Times.Once);
    }

    [Test]
    public void Register_ExistingUser_ReturnsFalseAndDoesNotSendEmail()
    {
        var repository = new Mock<IUserRepository>();
        repository.Setup(r => r.Exists("a@test.com")).Returns(true);
        var email = new Mock<IEmailSender>();
        var service = new UserRegistrationService(repository.Object, email.Object);

        var result = service.Register("Ayan", "a@test.com");

        Assert.That(result, Is.False);
        repository.Verify(r => r.Add(It.IsAny<User>()), Times.Never);
        email.Verify(e => e.SendWelcomeEmail(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void Register_EmailServiceThrows_ReturnsFalse()
    {
        var repository = new Mock<IUserRepository>();
        repository.Setup(r => r.Exists("a@test.com")).Returns(false);
        var email = new Mock<IEmailSender>();
        email.Setup(e => e.SendWelcomeEmail("a@test.com"))
             .Throws(new Exception("Email service is unavailable"));
        var service = new UserRegistrationService(repository.Object, email.Object);

        var result = service.Register("Ayan", "a@test.com");

        Assert.That(result, Is.False);
        email.Verify(e => e.SendWelcomeEmail("a@test.com"), Times.Once);
    }

    [Test]
    [Category("Smoke")]
    public void Register_EmptyEmail_ReturnsFalse()
    {
        var repository = new Mock<IUserRepository>();
        var email = new Mock<IEmailSender>();
        var service = new UserRegistrationService(repository.Object, email.Object);

        var result = service.Register("Ayan", "");

        Assert.That(result, Is.False);
        repository.Verify(r => r.Exists(It.IsAny<string>()), Times.Never);
    }
}

// Fake: простая ручная реализация интерфейсов без Moq.
public class FakeUserRepository : IUserRepository
{
    private readonly List<User> _users = new();

    public bool Exists(string email) => _users.Any(u => u.Email == email);
    public void Add(User user) => _users.Add(user);
}

public class FakeEmailSender : IEmailSender
{
    public List<string> SentEmails { get; } = new();
    public void SendWelcomeEmail(string email) => SentEmails.Add(email);
}

[TestFixture]
[Category("Regression")]
public class FakeObjectTests
{
    [Test]
    public void FakeRepository_StoresUserAndFakeEmailSenderRecordsEmail()
    {
        var repository = new FakeUserRepository();
        var email = new FakeEmailSender();
        var service = new UserRegistrationService(repository, email);

        var result = service.Register("Ayan", "a@test.com");

        Assert.That(result, Is.True);
        Assert.That(repository.Exists("a@test.com"), Is.True);
        Assert.That(email.SentEmails, Does.Contain("a@test.com"));
    }

    [Test]
    public void Register_SameEmailTwice_RejectsSecondRegistration()
    {
        var repository = new FakeUserRepository();
        var email = new FakeEmailSender();
        var service = new UserRegistrationService(repository, email);
        const string address = "a@test.com";

        Assert.That(service.Register("Ayan", address), Is.True);

        var secondRegistration = service.Register("Dana", address);

        Assert.That(secondRegistration, Is.False);
        Assert.That(email.SentEmails, Is.EqualTo(new[] { address }));
    }
}
