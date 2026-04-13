using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_JobProject.Models
{
    public class JobInsert
    {
        [Required(ErrorMessage ="Enter Job Title")]
        public string jobtitle { set; get; }
        [Required(ErrorMessage = "Enter Job Description")]
        public string jobdescription { set; get; }
        [Required(ErrorMessage = "Enter Salary")]
        public string jobsalary { set; get; }
        [Required(ErrorMessage = "Enter Skills Wanted")]
        public string jobskillwanted { set; get; }
        [Required(ErrorMessage = "Enter Experience")]
        public string jobexperience { set; get; }
        [Required(ErrorMessage = "Enter Job Location")]
        public string joblocation { set; get; }
        public string jobenddate { set; get; }
        public string jobstatus { set; get; }
        public string message { set; get; }
    }
}