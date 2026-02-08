
using Application.Logging;
using Microsoft.Extensions.Logging;


namespace Infrastructure.Logging
{
        internal sealed class AppLogger<T> : IAppLogger<T>
        {
            private readonly ILogger<T> _logger;

            public AppLogger(ILogger<T> logger)
            {
                _logger = logger;
            }

            public void LogInformation(string message, params object[] args)
                  => _logger.LogInformation(message, args);

            public void LogWarning(string message, params object[] args)
                => _logger.LogWarning(message, args);

            public void LogError(Exception exception, string message, params object[] args)
                => _logger.LogError(exception, message, args);
        }
    
}
