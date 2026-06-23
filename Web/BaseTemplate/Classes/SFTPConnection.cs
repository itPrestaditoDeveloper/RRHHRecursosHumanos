using BaseTemplate.Common;
using BaseTemplate.DB;
using BaseTemplate.Models.Planilla;
using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace BaseTemplate.Classes
{
    public class SFTPConnection
    {
        public bool EnviarArchivo(MemoryStream file, string fileName)
        {
            string host = ConfiguracionesManager.GetConfiguracion("ArchivoBac_sftpconnection_host");// "h2h.credomatic.com";
            string username = ConfiguracionesManager.GetConfiguracion("ArchivoBac_sftpconnection_username");//"H2H_COHONDUCAFE_HN";
            string password = ConfiguracionesManager.GetConfiguracion("ArchivoBac_sftpconnection_password");//"hzTaqfe8";
            int port = ConfiguracionesManager.GetConfiguracionId("ArchivoBac_sftpconnection_port");//222;
            try
            {
                using (var client = new SftpClient(host,port,username,password))
                {              
                    client.Connect();
                    if (client.IsConnected)
                    {
                        client.BufferSize = 4 * 1024; // bypass Payload error large files  
                        file.Position = 0;
                        client.UploadFile(file,"/IN/PPP/"+ fileName);
                        return true;                       
                    }
                    return false;
                }
            }
            catch (Exception e)
            {
                return false;
            }   
        }


        public bool RecibirArchivoRespuesta(MemoryStream file, string fileName)
        {
            string host = ConfiguracionesManager.GetConfiguracion("ArchivoBac_sftpconnection_host");// "h2h.credomatic.com";
            string username = ConfiguracionesManager.GetConfiguracion("ArchivoBac_sftpconnection_username");//"H2H_COHONDUCAFE_HN";
            string password = ConfiguracionesManager.GetConfiguracion("ArchivoBac_sftpconnection_password");//"hzTaqfe8";
            int port = ConfiguracionesManager.GetConfiguracionId("ArchivoBac_sftpconnection_port");//222;
            try
            {
                using (var client = new SftpClient(host, port, username, password))
                {
                    client.Connect();
                    if (client.IsConnected)
                    {
                        client.BufferSize = 4 * 1024; // bypass Payload error large files  
                        file.Position = 0;
                        client.DownloadFile("/OUT/BANSTA/BANSTA-"+ fileName, file);
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception e)
            {
                return false;
            }
        }

    }
}