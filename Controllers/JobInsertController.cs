using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_JobProject.Models;

namespace MVC_JobProject.Controllers
{
    public class JobInsertController : Controller
    {
        MVCProjectEntities dbobj = new MVCProjectEntities();
        // GET: JobInsert
        public ActionResult JobInsert_Pageload()
        {
            return View();
        }
        public ActionResult JobInsert_Click(JobInsert clsobj)
        {
            if(ModelState.IsValid)
            {
                var getmaxid = dbobj.sp_MaxIdLogin().FirstOrDefault();
                int mid = Convert.ToInt32(getmaxid);
                int regid = 0;
                if(mid==0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }
                dbobj.sp_jobinsert(regid, clsobj.jobtitle, clsobj.jobdescription, clsobj.jobsalary, clsobj.jobskillwanted, clsobj.jobexperience, clsobj.joblocation, clsobj.jobenddate, "Active");
                clsobj.message = "Job Inserted";
                return View("JobInsert_Pageload", clsobj);
            }
            return View("JobInsert_Pageload", clsobj);
        }
    }
}