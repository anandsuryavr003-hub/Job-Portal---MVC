using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_JobProject.Models;

namespace MVC_JobProject.Controllers
{
    public class CompanyController : Controller
    {
        MVCProjectEntities dbobj = new MVCProjectEntities();
        // GET: Company
        public ActionResult Company_Pageload()
        {
            return View();
        }
        public ActionResult Company_Click(CompanyInsert clsobj)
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
                dbobj.sp_companyinsert(regid, clsobj.companyname, clsobj.companyaddress, clsobj.websiteaddress, clsobj.companyemail, clsobj.companyphone);
                dbobj.sp_login(regid, clsobj.username, clsobj.password, "Company");
                clsobj.companymessage = "Inserted";

                return View("Company_Pageload");
            }
            return View("Company_Pageload");
        }
    }
}