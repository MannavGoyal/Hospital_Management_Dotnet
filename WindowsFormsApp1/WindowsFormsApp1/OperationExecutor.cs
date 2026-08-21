using System;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    internal static class OperationExecutor
    {
        private static readonly object LogLock = new object();

        public static void Run(string operation, Action action)
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                Report(operation, exception);
            }
        }

        public static void Report(string operation, Exception exception)
        {
            string message = DateTime.Now.ToString("s") + " - " + operation
                + " failed: " + exception.Message + Environment.NewLine
                + exception + Environment.NewLine;
            WriteLog(message);

            try
            {
                MessageBox.Show(
                    "The operation '" + operation + "' failed: " + exception.Message,
                    "Hospital Management System",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception logException)
            {
                WriteLog(
                    DateTime.Now.ToString("s")
                    + " - Could not show error message: "
                    + logException + Environment.NewLine);
            }
        }

        public static void WriteLog(string message)
        {
            try
            {
                string directory = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "HospitalManagement");
                Directory.CreateDirectory(directory);
                string path = Path.Combine(directory, "errors.log");

                lock (LogLock)
                {
                    File.AppendAllText(path, message);
                }
            }
            catch (Exception)
            {
                return;
            }
        }
    }
}
