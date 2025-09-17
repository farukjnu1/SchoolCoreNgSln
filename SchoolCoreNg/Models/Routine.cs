using System;
using System.Collections.Generic;

#nullable disable

namespace SchoolCoreNg.Models
{
    public partial class Routine
    {
        public int RoutineId { get; set; }
        public int? ClassId { get; set; }
        public string WeekDay { get; set; }
        public string PeriodName { get; set; }
        public int? CourseId { get; set; }
        public int? TeacherId { get; set; }
    }
}
