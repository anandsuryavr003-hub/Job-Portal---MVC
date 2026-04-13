using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using MVC_JobProject.Models;

namespace MVC_JobProject.Controllers
{
    public class ViewJobController : Controller
    {
        private MVCProjectEntities db = new MVCProjectEntities();

        // GET: ViewJob
        public ActionResult Index()
        {
            return View(db.JobInsert_Tab.ToList());
        }

        // GET: ViewJob/Details/5
        public ActionResult searchjob_click(JobInsert clsobj)
        {
            var jobs = db.JobInsert_Tab.AsQueryable();

            if (!string.IsNullOrWhiteSpace(clsobj.jobexperience))
            {
                jobs = jobs.Where(j => j.Job_Experience.Contains(clsobj.jobexperience));
            }

            if (!string.IsNullOrWhiteSpace(clsobj.jobskillwanted))
            {
                jobs = jobs.Where(j => j.Job_SkillWanted.Contains(clsobj.jobskillwanted));
            }

            if (!string.IsNullOrWhiteSpace(clsobj.joblocation))
            {
                jobs = jobs.Where(j => j.Job_Location.Contains(clsobj.joblocation));
            }
            if (!string.IsNullOrWhiteSpace(clsobj.jobsalary))
            {
                jobs = jobs.Where(j => j.Job_Salary.Contains(clsobj.jobsalary));
            }

            return View("Index", jobs.ToList());
        }

    }
}
