using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_JobProject.Models;

namespace MVC_JobProject.Controllers
{
    public class LoginController : Controller
    {
        MVCProjectEntities dbobj = new MVCProjectEntities();
        // GET: Login
        public ActionResult Login_Pageload()
        {
            return View();
        }
        public ActionResult Login_click(Login clsobj)
        {
            if (ModelState.IsValid)
            {
                var val = dbobj.sp_logincount(clsobj.username, clsobj.password).First();
                if (val == 1)
                {
                    var uid = dbobj.sp_loginid(clsobj.username, clsobj.password).FirstOrDefault();
                    Session["uid"] = uid;
                }
                var logtype = dbobj.sp_logintype(clsobj.username, clsobj.password).FirstOrDefault();
                if (logtype == "User")
                {
                    return RedirectToAction("Index","ViewJob");
                }
                else if (logtype == "Company")
                {
                    return RedirectToAction("JobInsert_Pageload", "JobInsert");
                }
                else
                {
                    ModelState.Clear();
                    clsobj.message = "Inavlid Login";
                    return View("Login_Pageload", clsobj);
                }
            }
            else
            {
                ModelState.Clear();
                clsobj.message = "Invalid Login";
                return View("Login_Pageload", clsobj);
            }
            return View("Login_Pageload", clsobj);
        }
    }
}