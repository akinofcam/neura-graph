using Microsoft.Extensions.Logging;

namespace NeuraGraph.Services
{
    public interface IService8
    {
        Task<string> ExecuteAsync(string input);
    }

    public class Service8 : IService8
    {
        private readonly ILogger<Service8> _logger;

        public Service8(ILogger<Service8> logger)
        {
            _logger = logger;
        }

        public async Task<string> ExecuteAsync(string input)
        {
            _logger.LogInformation($"Executing Service8 with input: \{input}\");
            return $"Result from Service8\";
        }
    }
}
