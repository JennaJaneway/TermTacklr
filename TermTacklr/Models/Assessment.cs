using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TermTacklr.Models
{
    public class Assessment
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int CourseId { get; set; }

        public string AssessmentName { get; set; } = string.Empty;

        public string AssessmentType { get; set; } = string.Empty;

        public string Notes { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool StartNotificationEnabled { get; set; }

        public bool EndNotificationEnabled { get; set; }
    }
}
