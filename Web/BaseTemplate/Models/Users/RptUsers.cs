using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Users
{
    public class RptUsers
    {
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Compamy { get; set; }
        public string Deparment { get; set; }
        public string Charge { get; set; }
        public bool Status { get; set; }
        public DateTime BirthDate { get; set; }
    }
}