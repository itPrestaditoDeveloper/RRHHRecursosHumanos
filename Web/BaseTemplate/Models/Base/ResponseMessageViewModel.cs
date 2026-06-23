using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Base
{
    public class ResponseMessageViewModel
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public bool Success { get; set; }
        public int Id { get; set; }
    }
}