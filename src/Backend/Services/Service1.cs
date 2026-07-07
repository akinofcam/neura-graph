using Microsoft.Extensions.Logging;

namespace NeuraGraph.Services
{
    public interface IService1
    {
        Task<string> ExecuteAsync(string input);
    }

    public class Service1 : IService1
    {
        private readonly ILogger<Service1> _logger;

        public Service1(ILogger<Service1> logger)
        {
            _logger = logger;
        }

        public async Task<string> ExecuteAsync(string input)
        {
            _logger.LogInformation($"Executing Service1 with input: \{input}\");
            return $"Result from Service1\";
        }
    }
}
