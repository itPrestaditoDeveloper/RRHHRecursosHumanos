using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Web;

namespace BaseTemplate.App_Service.EmailService
{
    public class SendEmailViewModel
    {
        public string DestinationEmail { get; set; }

        public string Subject { get; set; }

        public string Body { get; set; }

        //optional

        public string EmailName { get; set; }

        public Attachment Attachment { get; set; }
        public string AttachmentName { get; set; }


        public List<string> List_CC = new List<string>();

        public bool IsSent { get; set; }

        public int IdArea { get; set; }
    }
}