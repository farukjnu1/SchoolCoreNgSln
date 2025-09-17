using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolCoreNg.ViewModels
{
    public class VmRoutine
    {
        public int RoutineId { get; set; }
        public int? ClassId { get; set; }
        public string WeekDay { get; set; }
        public string PeriodName { get; set; }
        public int? CourseId { get; set; }
        public int? TeacherId { get; set; }
        public string ClassName { get; set; }
        public string CourseName { get; set; }
        public string TeacherName { get; set; }
    }

    public enum Periods
    {
        First, Second, Third, Fourth, Fifth, Sixth, Seventh, Eighth
    }

}
