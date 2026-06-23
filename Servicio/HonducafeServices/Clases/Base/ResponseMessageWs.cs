using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Base
{
    public class ResponseMessageWs
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public bool Success { get; set; }
    }
}