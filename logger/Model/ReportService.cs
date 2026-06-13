public class ReportService
{
    private readonly ILogger _logger;

    public ReportService(ILogger logger)
    {
        _logger = logger;
    }

    public void Generer()
    {
        _logger.Log("Génération du rapport");
    }
}