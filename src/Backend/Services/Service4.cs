using Microsoft.Extensions.Logging;

namespace NeuraGraph.Services
{
    public interface IService4
    {
        Task<string> ExecuteAsync(string input);
    }

    public class Service4 : IService4
    {
        private readonly ILogger<Service4> _logger;

        public Service4(ILogger<Service4> logger)
        {
            _logger = logger;
        }

        public async Task<string> ExecuteAsync(string input)
        {
            _logger.LogInformation($"Executing Service4 with input: \{input}\");
            return $"Result from Service4\";
        }
    }
}
