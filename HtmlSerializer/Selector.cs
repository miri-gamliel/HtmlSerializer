using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HtmlSerializer
{
    internal class Selector
    {
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; }
        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        public Selector()
        {
            Classes = new List<string>();
        }
        public static Selector Parse(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return null;

            var parts = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Selector root = new Selector();
            Selector current = root;  

            foreach (var part in parts)
            {
                string remaining = part;  
                string tag = null;
                string id = null;
                List<string> classes = new List<string>();

                int hashIndex = remaining.IndexOf('#');
                int dotIndex = remaining.IndexOf('.');

                int firstSpecial = -1;
                if (hashIndex >= 0 && dotIndex >= 0) firstSpecial = Math.Min(hashIndex, dotIndex);
                else if (hashIndex >= 0) firstSpecial = hashIndex;
                else if (dotIndex >= 0) firstSpecial = dotIndex;

                if (firstSpecial > 0)
                {
                    tag = remaining.Substring(0, firstSpecial);
                    remaining = remaining.Substring(firstSpecial);
                }
                else if (firstSpecial == -1)
                {
                    tag = remaining;
                    remaining = "";
                }

                while (!string.IsNullOrEmpty(remaining))
                {
                    if (remaining.StartsWith("#"))
                    {
                        remaining = remaining.Substring(1);
                        int nextDot = remaining.IndexOf('.');
                        int nextHash = remaining.IndexOf('#');

                        int end = new[] { nextDot, nextHash, remaining.Length }
                                  .Where(i => i >= 0).DefaultIfEmpty(remaining.Length).Min();

                        id = remaining.Substring(0, end);
                        remaining = remaining.Substring(end);
                    }
                    else if (remaining.StartsWith("."))
                    {
                        remaining = remaining.Substring(1);
                        int nextDot = remaining.IndexOf('.');
                        int nextHash = remaining.IndexOf('#');

                        int end = new[] { nextDot, nextHash, remaining.Length }
                                  .Where(i => i >= 0).DefaultIfEmpty(remaining.Length).Min();

                        classes.Add(remaining.Substring(0, end));
                        remaining = remaining.Substring(end);
                    }
                    else
                    {
                        break; 
                    }
                }

                if(HtmlHelper.Instance.HtmlTags.Contains(tag)||HtmlHelper.Instance.HtmlVoidTags.Contains(tag))
                     current.TagName = tag;
                current.Id = id;
                current.Classes = classes;

                if (part != parts.Last())
                {
                    current.Child = new Selector { Parent = current };
                    current = current.Child;  
                }
            }

            return root; 
        }
    }
}
