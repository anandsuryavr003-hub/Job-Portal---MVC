using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_JobProject.Models
{
    public class JobApplication
    {
        public string resume { get; set; }
        public int userId { get; set; }
        public string status { get; set; }
        public string date { get; set; }
        public string message { get; set; }
    }
}