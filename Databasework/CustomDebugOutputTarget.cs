using NLog.Targets;
using NLog.Layouts;

namespace Databasework
{
    internal class CustomDebugOutputTarget : TargetWithLayout
    {
        // Name property is inherited from the base Target class
        // Layout property is inherited from TargetWithLayout class

        protected override void Write(NLog.LogEventInfo logEvent)
        {
            string logMessage = this.Layout.Render(logEvent);
            System.Diagnostics.Debug.WriteLine(logMessage);
        }
    }
}