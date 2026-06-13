public class OrderService
{
    private readonly ILogger _logger;

    public OrderService(ILogger logger)
    {
        _logger = logger;
    }

    public void Valider(int orderId)
    {
        _logger.Log($"Validation commande {orderId}");
    }
}