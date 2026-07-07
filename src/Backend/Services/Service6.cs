using Microsoft.Extensions.Logging;

namespace NeuraGraph.Services
{
    public interface IService6
    {
        Task<string> ExecuteAsync(string input);
    }

    public class Service6 : IService6
    {
        private readonly ILogger<Service6> _logger;

        public Service6(ILogger<Service6> logger)
        {
            _logger = logger;
        }

        public async Task<string> ExecuteAsync(string input)
        {
            _logger.LogInformation($"Executing Service6 with input: \{input}\");
            return $"Result from Service6\";
        }
    }
}
