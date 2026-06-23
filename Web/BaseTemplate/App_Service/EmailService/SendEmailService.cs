using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Web;

namespace BaseTemplate.App_Service.EmailService
{
    public class SendEmailService
    {
        public string From_Email = "systembot@miprestadito.com";// "no-responder@miprestadito.com";
        private string From_Password = "Pr3st@2025#";
        private string Host = "mail.miprestadito.com";
        private int Port = 587;


        public string From_Email_Novanet = "systembot@novanetgroup.com";
        private string From_Password_Novanet = "SystemBot2024#";
        private string Host_Novanet = "mail.novanetgroup.com";
        private int Port_Novanet = 25;

        public async Task<bool> SendEmailAsync(SendEmailViewModel model)
        {
            bool isSend = false;

            try
            {
                var body = model.Body;
                var message = new MailMessage();
                message.To.Add(new MailAddress(model.DestinationEmail));
                message.From = new MailAddress(From_Email, string.IsNullOrEmpty(model.EmailName) ? "Prestadito" : model.EmailName);
                message.Subject = !string.IsNullOrEmpty(model.Subject) ? model.Subject : "Notification";
                message.Body = body;
                message.IsBodyHtml = true;

                foreach (var email in model.List_CC)
                {
                    message.CC.Add(new MailAddress(email));
                }

                if (model.Attachment != null) message.Attachments.Add(model.Attachment);

                using (var smtp = new SmtpClient(Host, Port))
                {
                    smtp.Host = "mail.miprestadito.com";
                    smtp.Port = 587;
                    smtp.Credentials = new System.Net.NetworkCredential(From_Email, From_Password);
                    smtp.EnableSsl = true;
                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                    await smtp.SendMailAsync(message);
                    smtp.Dispose();
                    isSend = true;
                }
            }
            catch (Exception ex)
            {
                await SendEmailException(ex, "Send email");
                throw ex;
            }

            return isSend;
        }



        public async Task<bool> SendEmailNovanetAsync(SendEmailViewModel model)
        {
            bool isSend = false;

            try
            {
                var body = model.Body;
                var message = new MailMessage();
                message.To.Add(new MailAddress(model.DestinationEmail));
                message.From = new MailAddress(From_Email_Novanet, string.IsNullOrEmpty(model.EmailName) ? "Novanet" : model.EmailName);
                message.Subject = !string.IsNullOrEmpty(model.Subject) ? model.Subject : "Notification";
                message.Body = body;
                message.IsBodyHtml = true;

                foreach (var email in model.List_CC)
                {
                    message.CC.Add(new MailAddress(email));
                }

                if (model.Attachment != null) message.Attachments.Add(model.Attachment);

                using (var smtp = new SmtpClient(Host_Novanet, Port_Novanet))
                {
                    smtp.Host = "mail.novanetgroup.com";
                    smtp.Port = 25;
                    smtp.Credentials = new System.Net.NetworkCredential(From_Email_Novanet, From_Password_Novanet);
                    smtp.EnableSsl = false;
                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    //ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                    await smtp.SendMailAsync(message);
                    smtp.Dispose();
                    isSend = true;
                }
            }
            catch (Exception ex)
            {
                await SendEmailException(ex, "Send email");
                using (var log = new EventLog("Application"))
                {
                    log.Source = "Application";
                    log.WriteEntry((ex.InnerException?.Message ?? ex.Message) + ": " + ex.StackTrace, EventLogEntryType.Error, 101, 1);

                    
                }

                throw ex;
            }

            return isSend;
        }


        public async Task<bool> SendEmailException(Exception e, string title)
        {
            bool isSend = false;

            try
            {
                var message = new MailMessage();
                message.To.Add(new MailAddress("eduardo.perez@miprestadito.com"));
                message.From = new MailAddress(From_Email, "Exception Error");
                message.Subject = "Exception Error!";
                message.Body = (e.InnerException?.Message ?? e.Message) + ": " + e.StackTrace;


                using (var smtp = new SmtpClient(Host, Port))
                {
                    smtp.Credentials = new System.Net.NetworkCredential(From_Email, From_Password);
                    smtp.EnableSsl = true;
                    ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                    await smtp.SendMailAsync(message);
                    smtp.Dispose();
                    isSend = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return isSend;
        }



    }
}