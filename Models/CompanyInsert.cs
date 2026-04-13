using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_JobProject.Models
{
    public class CompanyInsert
    {
        [Required(ErrorMessage ="Enter Name")]
        public string companyname { set; get; }
        [Required(ErrorMessage ="Enter Address")]
        public string companyaddress { set; get; }
        [Required(ErrorMessage ="Enter Website Address")]
        public string websiteaddress { set; get; }
        [Required(ErrorMessage ="Enter Email")]
        [EmailAddress(ErrorMessage ="Enter valid Email")]
        public string companyemail { set; get; }
        [Required(ErrorMessage ="Enter Phone Number")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter valid 10-digit phone number")]
        public string companyphone { set; get; }
        [Required(ErrorMessage ="Enter Username")]
        public string username { set; get; }
        public string password { set; get; }
        [Compare("password",ErrorMessage ="Password not matching")]
        public string cpassword { set; get; }
        public string companymessage { set; get; }
    }
}