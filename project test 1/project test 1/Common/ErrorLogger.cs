using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace project.Common
{
    class ErrorLogger
    {
        private static string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log.txt");
               
            public static bool Log(Exception ex, string operation)
            {
                try
                {
                    using (StreamWriter writer =
                        new StreamWriter(filePath, true))
                    {
                        writer.WriteLine("--------------------------------");

                        writer.WriteLine("Date: " +
                            DateTime.Now.ToString("dd-MM-yyyy"));

                        writer.WriteLine("Time: " +
                            DateTime.Now.ToString("hh:mm:ss tt"));

                        writer.WriteLine("Operation: " + operation);

                        writer.WriteLine("Exception Type: " +
                            ex.GetType().Name);

                        writer.WriteLine("Error Message: " +
                            ex.Message);

                        writer.WriteLine("Stack Trace: " +
                            ex.StackTrace);

                        writer.WriteLine("--------------------------------");
                        writer.WriteLine();
                    }

                    return true;
                }
                catch (Exception logException)
                {
                    System.Diagnostics.Debug.WriteLine(
                        logException.Message);

                    return false;
                }
            }
        
    }
}

