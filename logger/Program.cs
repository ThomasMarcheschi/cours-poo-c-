using System;

namespace Logger
{
    class Program
    {
        static void Main(string[] args)
        {
            ILogger logger = new ConsoleLogger();
            ILogger fileLogger = new FileLogger("logs.txt");

            var userService = new UserService(logger);
            userService.Inscrire("user@example.com");

            var orderService = new OrderService(fileLogger);
            orderService.Valider(124);
            orderService.Valider(125);
            orderService.Valider(126);

            var reportService = new ReportService(logger);
            reportService.Generer();
        }
    }
}