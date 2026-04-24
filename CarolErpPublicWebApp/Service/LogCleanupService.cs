namespace CarolErpPublicWebApp.Service
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

  
        public class LogCleanupService
        {
            private readonly string _logDirectory;

            public LogCleanupService(string logDirectory)
            {
                _logDirectory = logDirectory;
            }

            public void CleanupOldLogs()
            {
                if (!Directory.Exists(_logDirectory))
                {
                    // Create the directory if it does not exist
                    Directory.CreateDirectory(_logDirectory);
                    return; // Exit the method since there are no logs to clean
                }
                // Get today's date in the format used for log files
                var today = DateTime.Now.ToString("yyyy-MM-dd"); // Adjust format as needed
                var logFiles = Directory.GetFiles(_logDirectory, "*.log"); // Adjust extension if needed

                foreach (var logFile in logFiles)
                {
                    var fileName = Path.GetFileName(logFile);
                    // Check if the file name does not contain today's date
                    if (!fileName.Contains(today))
                    {
                        try
                        {
                            File.Delete(logFile);
                        }
                        catch (Exception ex)
                        {
                            // Handle exceptions (e.g., log the error)
                            Console.WriteLine($"Error deleting file {logFile}: {ex.Message}");
                        }
                    }
                }
            }
        }
    

}
