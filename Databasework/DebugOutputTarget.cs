using NLog.Targets;

namespace Databasework
{
    internal class DebugOutputTarget : Target
    {
        public string Name { get; set; }
        public string Layout { get; set; }
    }
}