using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_JobProject.Models;

namespace MVC_JobProject.Controllers
{
    public class JobApplicationController : Controller
    {
        MVCProjectEntities dbobj = new MVCProjectEntities();
        // GET: JobApplication
        public ActionResult JobApplication_Pageload()
        {
            return View();
        }
        public ActionResult JobApplication_Click(JobApplication clsobj, HttpPostedFileBase file)
        {
           if (ModelState.IsValid)
           {
           if (file != null && file.ContentLength > 0)
        {
            string fname = Path.GetFileName(file.FileName);
            var s = Server.MapPath("~/Resume");
            string pa = Path.Combine(s, fname);
            file.SaveAs(pa);
            var fullpath = Path.Combine("~\\Resume", fname);
            clsobj.resume = fullpath;
        }
                var getmaxid = dbobj.sp_MaxIdLogin().FirstOrDefault();
                int mid = Convert.ToInt32(getmaxid);
                int regid = 0;
                if (mid == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }
                if (string.IsNullOrEmpty(clsobj.date))
                {
                    clsobj.date = "DateTime.Now.ToString()";
                }

                if (string.IsNullOrEmpty(clsobj.status))
        {
            clsobj.status = "Pending";
        }
                int userId = Convert.ToInt32(Session["uid"]);
                int jobId = Convert.ToInt32(Request["jobId"]);

                dbobj.sp_JobApplication(jobId,userId, clsobj.resume, clsobj.status, clsobj.date);

        clsobj.message = "Application submitted";

        return View("JobApplication_Pageload", clsobj);
    }

    return View("JobApplication_Pageload", clsobj);
}
    }
}