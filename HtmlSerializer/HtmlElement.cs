using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HtmlSerializer
{
    internal class HtmlElement
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<Attribute> Attributes { get; set; }
        public List<string> Classes { get; set; }
        public string InnerHtml { get; set; }
        public HtmlElement Parent { get; set; }
        public List<HtmlElement> Children { get; set; }
        public HtmlElement()
        {
            Attributes=new List<Attribute>();
            Children=new List<HtmlElement>();
            Classes=new List<string>();
        }
        public IEnumerable<HtmlElement> Descendants()
        {
            Queue<HtmlElement> queue = new Queue<HtmlElement>();
            queue.Enqueue(this);

            while (queue.Count > 0)
            {
                HtmlElement current = queue.Dequeue();

                yield return current;

                foreach (var child in current.Children)
                {
                    queue.Enqueue(child);
                }
            }
        }
        public List<HtmlElement> Ancestors()
        {
            List<HtmlElement> ancestors = new List<HtmlElement>();
            HtmlElement current = this.Parent;

            while (current != null)
            {
                ancestors.Add(current); 
                current = current.Parent;
            }

            return ancestors; 
        }

        public override string? ToString()
        {
            string idPart = string.IsNullOrEmpty(Id) ? "" : $" Id='{Id}'";
            string classesPart = (Classes != null && Classes.Count > 0) ? $" Classes=[{string.Join(", ", Classes)}]" : "";
            int childrenCount = Children?.Count ?? 0;

            return $"<{Name}{idPart}{classesPart}> (Children: {childrenCount})";
        }
    }
}
