using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SchoolCoreNg.Models;
using SchoolCoreNg.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolCoreNg.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassRoutineController : ControllerBase
    {
        SchoolDbContext _ctx = null;

        public ClassRoutineController()
        {
        }

        [HttpGet("[action]")]
        public List<Course> GetCourse()
        {
            _ctx = new SchoolDbContext();
            return _ctx.Courses.OrderBy(x=>x.CourseName).ToList();
        }

        [HttpGet("[action]")]
        public List<Class> GetClass()
        {
            _ctx = new SchoolDbContext();
            return _ctx.Classes.ToList();
        }

        [HttpGet("[action]")]
        public List<VmRoutine> GetRoutineByClass([FromQuery]int id)
        {
            _ctx = new SchoolDbContext(); var listRoutineVm = new List<VmRoutine>();
            var listRoutine = (
                from r in _ctx.Routines
                join cl in _ctx.Classes on r.ClassId equals cl.ClassId
                join cr in _ctx.Courses on r.CourseId equals cr.CourseId
                join t in _ctx.Teachers on r.TeacherId equals t.TeacherId
                where r.ClassId == id
                select new VmRoutine
                {
                    ClassId = r.ClassId,
                    ClassName = cl.ClassName,
                    CourseId = r.CourseId,
                    CourseName = cr.CourseName,
                    PeriodName = r.PeriodName,
                    RoutineId = r.RoutineId,
                    TeacherId = r.TeacherId,
                    TeacherName = t.TeacherName,
                    WeekDay = r.WeekDay
                }).ToList();
            foreach (string day in Enum.GetNames(typeof(DayOfWeek)))
            {
                foreach (string period in Enum.GetNames(typeof(Periods)))
                {
                    var oRoutineVm = new VmRoutine();
                    var oPeriod = listRoutine.Where(x => x.WeekDay == day && x.PeriodName == period).FirstOrDefault();
                    if (oPeriod == null)
                    {
                        oRoutineVm.ClassId = id;
                        oRoutineVm.CourseId = 0;
                        oRoutineVm.PeriodName = period;
                        oRoutineVm.RoutineId = 0;
                        oRoutineVm.TeacherId = 0;
                        oRoutineVm.WeekDay = day;
                        oRoutineVm.ClassName = "";
                        oRoutineVm.TeacherName = "";
                        oRoutineVm.CourseName = "";
                    }
                    else
                    {
                        oRoutineVm.ClassId = id;
                        oRoutineVm.CourseId = oPeriod.CourseId;
                        oRoutineVm.PeriodName = period;
                        oRoutineVm.RoutineId = oPeriod.RoutineId;
                        oRoutineVm.TeacherId = oPeriod.TeacherId;
                        oRoutineVm.WeekDay = day;
                        oRoutineVm.ClassName = oPeriod.ClassName;
                        oRoutineVm.TeacherName = oPeriod.TeacherName;
                        oRoutineVm.CourseName = oPeriod.CourseName;
                    }
                    listRoutineVm.Add(oRoutineVm);
                }
            }
            return listRoutineVm;
        }

        [HttpPost("[action]")]
        public VmRoutine SetRoutine([FromBody] VmRoutine model)
        {
            _ctx = new SchoolDbContext();
            var oRoutine = _ctx.Routines.Where(x => x.WeekDay == model.WeekDay && x.PeriodName == model.PeriodName && x.TeacherId == model.TeacherId).FirstOrDefault();
            if (oRoutine == null)
            {
                oRoutine = new Routine();
                oRoutine.ClassId = model.ClassId;
                oRoutine.CourseId = model.CourseId;
                oRoutine.PeriodName = model.PeriodName;
                oRoutine.TeacherId = model.TeacherId;
                oRoutine.WeekDay = model.WeekDay;
                _ctx.Routines.Add(oRoutine);
            }
            else
            {
                oRoutine.ClassId = model.ClassId;
                oRoutine.CourseId = model.CourseId;
                oRoutine.PeriodName = model.PeriodName;
                oRoutine.TeacherId = model.TeacherId;
                oRoutine.WeekDay = model.WeekDay;
            }
            _ctx.SaveChanges();
            var oClass = _ctx.Classes.Where(x => x.ClassId == model.ClassId).FirstOrDefault();
            model.ClassName = oClass == null ? "" : oClass.ClassName;
            return model;
        }

        [HttpDelete]
        public VmRoutine Delete([FromQuery] int id)
        {
            _ctx = new SchoolDbContext(); var model = new VmRoutine();
            var oRoutine = _ctx.Routines.Where(x => x.RoutineId == id).FirstOrDefault();
            if (oRoutine != null)
            {
                _ctx.Routines.Remove(oRoutine);
                _ctx.SaveChanges();
                var oClass = _ctx.Classes.Where(x => x.ClassId == oRoutine.ClassId).FirstOrDefault();
                model.ClassName = oClass == null ? "" : oClass.ClassName;
                model.ClassId = oClass == null ? 0 : oClass.ClassId;
            }
            return model;
        }

    }

}
