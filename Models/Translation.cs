using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using System.Runtime.CompilerServices;

namespace Advanced_InventoryApp.Models
{
    /// <summary>
    /// Translation struct help to get the text for the user 
    /// </summary>
    public struct Translation
    {
        // store like : 
        // translation["en"]["Login"]["Title"] = "Login to your account";
        private static Dictionary<string , Dictionary<string , Dictionary<string , string>>> translation;
        public static string _UserLanguage { get; private set; } = "en";

        // set translation Dictionary 
        public static void TranslateManager()
        {
            string json = File.ReadAllText(StorageHelper.TranslateJsonFile);
            translation = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, Dictionary<string, string>>>>(json);
        }
        // set user language code 
        public static void SetUserLanguage(string langCode)
        {
            _UserLanguage = langCode;
        }
        // get the text from the language json file 
        // like : ["en"]["MainForm"]["Balance"] this show balance in english for the main form 
        public static string GetText(string lang ,string FormName , string Key)
        {
            Translation.TranslateManager();
            return translation[lang][FormName][Key];
        }
    }
}
