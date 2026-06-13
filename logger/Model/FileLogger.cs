public class FileLogger : ILogger
{
    private readonly string _filePath;

    public FileLogger(string filePath)
    {
        _filePath = filePath;
    }

    public void WriteLog(string message)
    {
        string logMessage = $"[{DateTime.Now:HH:mm:ss}] {message}";
        File.AppendAllText(_filePath, logMessage + Environment.NewLine);
    }

    public void Log(string message)
    {
        WriteLog(message);
    }
}