
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Debugging.Classes
{
    public static class CustomDebugConfig
    {
        public static void ConfigureDebugging()
        {
            string path = "diagnosticsfiles";

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            // Optional: Keep DefaultTraceListener to keep Output window logging
            var defaultListener = new DefaultTraceListener();

            var consoleListener = new ConsoleTraceListener();

            var textFileListener = new TextWriterTraceListener(Path.Combine(path, "log.txt"));
            var xmlFileListener = new XmlWriterTraceListener(Path.Combine(path, "log.xml"));


            // Add custom listeners
            Trace.Listeners.Add(defaultListener);
            Trace.Listeners.Add(consoleListener);
            Trace.Listeners.Add(textFileListener);
            Trace.Listeners.Add(xmlFileListener);
            // Enable auto-flush for immediate output
            Trace.AutoFlush = true;
        }
    }
}
