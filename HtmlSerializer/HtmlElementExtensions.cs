using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HtmlSerializer
{
    internal static class HtmlElementExtensions
    {
        public static HashSet<HtmlElement> FindBySelector(this HtmlElement element, Selector selector)
        {
            HashSet<HtmlElement> results = new HashSet<HtmlElement>();
            FindBySelectorRecursive(element, selector, results);
            return results;
        }

        private static void FindBySelectorRecursive(HtmlElement currentElement, Selector selector, HashSet<HtmlElement> results)
        {
            if (selector == null) return; 

            foreach (var descendant in currentElement.Descendants())
            {
                bool matches = true;

                if (!string.IsNullOrEmpty(selector.TagName))
                    matches &= string.Equals(descendant.Name, selector.TagName, StringComparison.OrdinalIgnoreCase);

                if (!string.IsNullOrEmpty(selector.Id))
                    matches &= descendant.Id == selector.Id;

                if (selector.Classes != null && selector.Classes.Count > 0)
                    matches &= selector.Classes.All(c => descendant.Classes.Contains(c));

                if (matches)
                {
                    if (selector.Child == null)
                    {
                        results.Add(descendant);
                    }
                    else
                    {
                        FindBySelectorRecursive(descendant, selector.Child, results);
                    }
                }
            }
        }
    }
}
