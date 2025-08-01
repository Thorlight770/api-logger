namespace api.logger
{
    public class LoggerModel
    {
        /// <summary>
        /// Logging level of the message.
        /// Values can be:
        /// Information, Warning, Error, Critical
        /// </summary>
        //[SwaggerSchema(Description = "Information, Warning, Error, Critical")]
        public string? Level { get; set; } // Information, Warning, Error, Critical
        /// <summary>
        /// The log message content.
        /// Values can be any string, typically JSON or plain text.
        /// </summary>
        //[SwaggerSchema(Description = "The log message like json or something else")]
        public string? Message { get; set; } // The log message like json or something else
    }
}
