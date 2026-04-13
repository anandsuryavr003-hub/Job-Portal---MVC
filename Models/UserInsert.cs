using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_JobProject.Models
{
    public class UserInsert
    {
        [Required(ErrorMessage = "Enter the Name")]
        public string name { set; get; }
        [Required(ErrorMessage = "Enter the Age")]
        [Range(18, 50, ErrorMessage = "Not Eligible")]
        public int age { set; get; }
        [Required(ErrorMessage = "Enter Email")]
        [EmailAddress(ErrorMessage = "Enter valid Email Address")]
        public string email { set; get; }
        [Required(ErrorMessage = "Enter Address")]
        public string address { set; get; }
        [Required(ErrorMessage = "Enter Phone Number")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter valid 10-digit phone number")]
        public string phone { set; get; }
        [Required(ErrorMessage = "Enter your Skill")]
        public string skill { set; get; }
        [Required(ErrorMessage = "Enter your Experience")]
        public int experience { set; get; }
        [Required(ErrorMessage = "Enter your Education ")]
        public string education { set; get; }
        public string photo { set; get; }
        public string gender { set; get; }
        [Required(ErrorMessage = "Enter the Username")]
        public string username { set; get; }
        public string password { set; get; }
        [Compare("password", ErrorMessage ="Password not matching")]
        public string cpassword { set; get; }
        public string message { set; get; }
        public int StateId { set; get; }
        public string StateName { set; get; }
    }
    public class StClass
    {
        public int StateId { set; get; }
        public string StateName { set; get; }
    }
}