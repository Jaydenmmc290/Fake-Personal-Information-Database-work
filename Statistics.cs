using System;
using System.Collections.Generic;

namespace Databasework
{
    public class Statistics
    {
        public int TotalRecords { get; set; }
        public double AverageAge { get; set; }
        public int MaxAge { get; set; }
        public int MinAge { get; set; }
        public string OldestPersonName { get; set; }
        public string YoungestPersonName { get; set; }
        public int RecordsThisMonth { get; set; }
        public int RecordsThisYear { get; set; }
        public Dictionary<string, int> AgeDistribution { get; set; }

        public Statistics()
        {
            AgeDistribution = new Dictionary<string, int>();
            OldestPersonName = "N/A";
            YoungestPersonName = "N/A";
        }
    }
    public void SomeMethod() {
        toolStripProgressBar.Style = System.Windows.Forms.ToolStripProgressBarStyle.Marquee;
    }
}