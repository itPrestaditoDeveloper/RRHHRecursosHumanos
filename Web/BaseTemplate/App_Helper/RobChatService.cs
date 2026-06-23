using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace BaseTemplate.App_Helper
{
    public static class RobChatService
    {
        public async static Task<string> EnviarWhatsapp(string fcTelefono, string fcMensaje, string fcURLAdjunto = "")
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Post, "http://srv2.rob.chat/REST_API/RobChat/EnviarTexto");
            request.Headers.Add("comercioId", "");
            request.Headers.Add("token", "");
            request.Headers.Add("key", "");

            var content = new MultipartFormDataContent();
            content.Add(new StringContent("17"), "comercioId");
            content.Add(new StringContent("RC17"), "token");
            content.Add(new StringContent("886797b264d4be178fe0236e0dabc906"), "key");
            content.Add(new StringContent("504" + fcTelefono), "para");
            content.Add(new StringContent(fcMensaje), "mensaje");
            content.Add(new StringContent(fcURLAdjunto), "adjunto");
            request.Content = content;
            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }


        public async static Task<bool> UploadFileServer148(HttpPostedFileBase file)
        {
            using (var client = new HttpClient())
            {
                using (var content = new MultipartFormDataContent())
                {
                    try
                    {
                        content.Add(new StreamContent(file.InputStream), "documento", file.FileName);
                        var requestUri = $@"https://orion.novanetgroup.com/ImagenesOrion.ashx?type=guardar&carpeta=Documento\WA";
                        var result = await client.PostAsync(requestUri, content);


                        return true;
                    }
                    catch (Exception ex)
                    {

                        return false;
                    }
                }

            }
        }
    }


    
}