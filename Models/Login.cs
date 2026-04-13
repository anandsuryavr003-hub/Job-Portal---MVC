using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_JobProject.Models
{
    public class Login
    {
        [Required(ErrorMessage ="Enter Username")]
        public string username { set; get; }
        [Required(ErrorMessage ="Enter Password")]
        public string password { set; get; }
        public string logtype { set; get; }
        public string message { set; get; }
    }
}