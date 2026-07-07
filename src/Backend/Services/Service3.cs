using Microsoft.Extensions.Logging;

namespace NeuraGraph.Services
{
    public interface IService3
    {
        Task<string> ExecuteAsync(string input);
    }

    public class Service3 : IService3
    {
        private readonly ILogger<Service3> _logger;

        public Service3(ILogger<Service3> logger)
        {
            _logger = logger;
        }

        public async Task<string> ExecuteAsync(string input)
        {
            _logger.LogInformation($"Executing Service3 with input: \{input}\");
            return $"Result from Service3\";
        }
    }
}
