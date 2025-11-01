using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace HtmlSerializer
{
    internal class HtmlHelper
    {
        private readonly static HtmlHelper _instance = new HtmlHelper();
        public static HtmlHelper Instance =>_instance;
        public string[] HtmlTags { get; set; }
        public string[] HtmlVoidTags { get; set; }
        private HtmlHelper() 
        {
            HtmlTags = LoadJsonArray("JSON Files/HtmlTags.json");
            HtmlVoidTags = LoadJsonArray("JSON Files/HtmlVoidTags.json");
        }
        private static string[] LoadJsonArray(string path)
        {
            try
            {
                if (!File.Exists(path))
                    throw new FileNotFoundException($"File not found: {path}");

                string content = File.ReadAllText(path);

                var result = JsonSerializer.Deserialize<string[]>(content);

                return result ?? Array.Empty<string>(); 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading JSON file '{path}': {ex.Message}");
                return Array.Empty<string>();
            }
        }
    }
}
