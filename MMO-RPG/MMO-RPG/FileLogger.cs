using System;
using System.IO;
using System.Text;

namespace MMO_RPG
{
    internal class FileLogger : ILogger
    {

        private readonly string filepath;
        private readonly ILogFormatter formatter;
 
        public FileLogger(string filepath, ILogFormatter formatter)
        {
            if (string.IsNullOrWhiteSpace(filepath))
            {
                throw new ArgumentException("File path cannot be empty");
            }

            this.filepath = filepath;
            this.formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));
        }

        public void Log(LogEvent logEvent)
        {
            string message = formatter.Format(logEvent);

            using (StreamWriter writer = new StreamWriter(filepath, true, Encoding.UTF8))
            {
                writer.WriteLine(message);
            }
        }
    }
}
