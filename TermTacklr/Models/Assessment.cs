using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TermTacklr.Models
{
    internal class Assessment
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int CourseId { get; set; }

        public string AssessmentName { get; set; } = string.Empty;

        public string AssessmentType { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool StartNotificationEnabled { get; set; }

        public bool EndNotificationEnabled { get; set; }
    }
}
