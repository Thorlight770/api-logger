using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace api.logger.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoggerController : ControllerBase
    {
        private readonly ILogger<LoggerController> _logger;

        public LoggerController(ILogger<LoggerController> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        [Route("PushCustomLogger")]
        public LoggerModel CustomeLogger(LoggerModel model)
        {
            if (model.Level == "Information")
            {
                _logger.LogInformation(model.Message);
            }
            else if (model.Level == "Warning")
            {
                _logger.LogWarning(model.Message);
            }
            else if (model.Level == "Error")
            {
                _logger.LogError(model.Message);
            }
            else if (model.Level == "Critical")
            {
                _logger.LogCritical(model.Message);
            }
            return model;
        }

        [HttpPost]
        [Route("PushConsoleLog")]
        public LoggerModel ConsoleLog(LoggerModel model)
        {
            var str = string.Format("[{0}] : {1}", model.Level, model.Message);
            Console.WriteLine(str);
            return model;
        }
    }
}
