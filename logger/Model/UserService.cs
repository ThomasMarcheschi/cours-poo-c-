public class UserService
{

    private readonly ILogger _logger;

    public UserService(ILogger logger)
    {
        _logger = logger;
    }

    public void Inscrire(string email)
    {
        _logger.Log($"Inscription : {email}");
    }
}