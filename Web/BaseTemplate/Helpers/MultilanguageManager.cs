using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace BaseTemplate.Helpers
{
    public static class MultiLanguageManager
    {

        public static string GetTranslatedMessage(int idDictionary)
        {

            return string.Empty;
            //var idlanguage = Convert.ToInt32(HttpContext.Current.Request.Cookies["idLanguage"]?.Value ?? ConfigurationManager.AppSettings["IdDefaultLanguage"]);

            //var currentDictionaryKey = MemoryLoaderManager.ListaDictionaries.FirstOrDefault(x => x.IdDictionary == idDictionary)?.IdDictionary??0;
            //return MemoryLoaderManager.ListaMessage.FirstOrDefault(x => x.IdDictionary == currentDictionaryKey && x.IdLanguage == idlanguage)?.Message ?? $"No hay mensaje especificado para messagekey {idDictionary}";
        }

        public static string GetTranslatedMessage(int idDictionary, int idlanguage)
        {
            return string.Empty;
            //var currentDictionaryKey = MemoryLoaderManager.ListaDictionaries.FirstOrDefault(x => x.IdDictionary == idDictionary)?.IdDictionary??0;
            //return MemoryLoaderManager.ListaMessage.FirstOrDefault(x => x.IdDictionary == currentDictionaryKey && x.IdLanguage == idlanguage)?.Message ?? $"No hay mensaje especificado para messagekey {idDictionary}";
        }
    }
}