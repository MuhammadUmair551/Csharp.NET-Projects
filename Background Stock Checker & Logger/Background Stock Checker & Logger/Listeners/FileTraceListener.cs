using System.Diagnostics;
namespace Background_Stock_Checker___Logger.Listeners
{
    public class FileTraceListener : TraceListener
    {
        private readonly string _filePath;

        public FileTraceListener(string path)
        {
            _filePath = path;
        }

        public override void Write(string? message)
        {
            File.AppendAllText(_filePath, message);
        }

        public override void WriteLine(string? message)
        {
            File.AppendAllText(_filePath, message + Environment.NewLine);
        }
    }
}
