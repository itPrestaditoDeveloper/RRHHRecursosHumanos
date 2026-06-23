using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace BaseTemplate.Classes.Reflection
{
    public class ImageSupport
    {
        //public HttpPostedFileBase File { get; set; }
        public byte[] ImageArray { get; set; }
        public HttpPostedFileBase File { get; set; }
        public ImageSupport()
        {

        }

        public ImageSupport(HttpPostedFileBase File)
        {
            try
            {
                using (var br = new BinaryReader(File.InputStream))
                {
                    ImageArray = br.ReadBytes(Convert.ToInt32(File.InputStream.Length));
                }
            }
            catch (Exception ex)
            {
                ImageArray = new byte[] {0};
            }
            
        }

    }
}