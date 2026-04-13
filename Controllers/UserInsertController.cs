using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_JobProject.Models;

namespace MVC_JobProject.Controllers
{
    public class UserInsertController : Controller
    {
        MVCProjectEntities dbobj = new MVCProjectEntities();
        // GET: UserInsert
        public ActionResult UserInsert_Pageload()
        {
            List<StClass> Stlist = new List<StClass>
            {
                new StClass{StateId=1,StateName="Kerala"},
                new StClass{StateId=2,StateName="TamilNadu"},
                new StClass{StateId=3,StateName="Delhi"},
                new StClass{StateId=4,StateName="Karnataka"},
            };
            ViewBag.Selstate = new SelectList(Stlist, "StateId", "StateName");
            return View();
        }
        public ActionResult UserInsert_Click(UserInsert clsobj,HttpPostedFileBase file,FormCollection form)
        {
            if(ModelState.IsValid)
            {
                if(file.ContentLength>0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/PHS");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~\\PHS", fname);
                    clsobj.photo = fullpath;
                }
                List<StClass> Stlist = new List<StClass>
                {
                    new StClass{StateId=1,StateName="Kerala"},
                    new StClass{StateId=2,StateName="TamilNadu"},
                    new StClass{StateId=3,StateName="Delhi"},
                    new StClass{StateId=4,StateName="Karnataka"},
                };
                ViewBag.Selstate = new SelectList(Stlist, "StateId", "StateName");

                int selectedId = Convert.ToInt32(form["ddlstate"]);
                StClass selectItem = Stlist.FirstOrDefault(c => c.StateId == selectedId);
                clsobj.StateId = selectItem.StateId;
                clsobj.StateName = selectItem.StateName;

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
                dbobj.sp_insert(regid, clsobj.name, clsobj.age, clsobj.email, clsobj.address, clsobj.StateName, clsobj.phone, clsobj.skill, clsobj.experience, clsobj.education, clsobj.photo, clsobj.gender);
                dbobj.sp_login(regid, clsobj.username, clsobj.password,"User");
                clsobj.message = "Registered Successfully";
                return View("UserInsert_Pageload", clsobj);
            }
            else
            {
                List<StClass> Stlist = new List<StClass>
                {
                    new StClass{StateId=1,StateName="Kerala"},
                    new StClass{StateId=2,StateName="TamilNadu"},
                    new StClass{StateId=3,StateName="Delhi"},
                    new StClass{StateId=4,StateName="Karnataka"},
                };
                ViewBag.Selstate = new SelectList(Stlist, "StateId", "StateName");
                return View("UserInsert_Pageload", clsobj);
            }
            return View("UserInsert_Pageload", clsobj);
        }
    }
}