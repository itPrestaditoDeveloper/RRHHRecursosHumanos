using BaseTemplate.Controllers;
using Spire.Doc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Threading.Tasks;
using System.Web;

namespace BaseTemplate.App_Service.EmailService
{
    public class EmailTemplateService
    {
        private SendEmailService _emailService;
        public string pathToOpen { get; set; }
        public string pathToSave { get; set; }
        public Dictionary<string, string> DictionaryList = new Dictionary<string, string>();
        public EmailTemplateService()
        {
            _emailService = new SendEmailService();
        }

        private Attachment GeneratePDFAttachment()
        {
            Document doc = new Document();

            doc.LoadFromFile(pathToOpen);

            foreach (var item in DictionaryList)
            {
                doc.Replace("{" + item.Key + "}", item.Value ?? "", true, true);
            }

            doc.SaveToFile(pathToSave, FileFormat.PDF);
            doc.Close();

            var attachmentFile = new Attachment(pathToSave, MediaTypeNames.Application.Octet);
            return attachmentFile;
        }

        public async Task<bool> EnviarPlanilla(SendEmailViewModel model)
        {
            var baseController = new BaseController();
            var confNovanet = baseController.GetConfiguracion("Area_IdAreaNovanet").Split(',').Select(x => Convert.ToInt32(x)).ToList();

            if(confNovanet.Any(x => x == model.IdArea))
            {
                return await _emailService.SendEmailAsync(model);
            }
            return await _emailService.SendEmailAsync(model);
        }

    }
}