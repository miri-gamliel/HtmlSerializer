using HtmlSerializer;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

var html =await Load("https://learn.malkabruk.co.il/practicode/projects/pract-2/#_3") ;

var cleanHtml=new Regex(@"[\t\n\r\f\v]").Replace(html,"");

var htmlLines=new Regex("<(.*?)>").Split(cleanHtml).Where(s=>!string.IsNullOrWhiteSpace(s));

//var a= "metaname=\"viewport\"content=\"width=device-width,initial-scale=1,shrink-to-fit=no\"";
HtmlElement root=new HtmlElement { Name = "html",Parent=null};
var first=htmlLines.FirstOrDefault(s => s.StartsWith("html"));

var attributes=new Regex("([^\\s]*?)=\"(.*?)\"").Matches(first);
foreach (Match attribute in attributes) 
    root.Attributes.Add(new HtmlSerializer.Attribute { Key = attribute.Groups[1].Value, Value = attribute.Groups[2].Value });
root.Id=root.Attributes.FirstOrDefault(a => a.Key == "id")?.Value;
root.Classes = root.Attributes.FirstOrDefault(a => a.Key == "class")?.Value.Split(' ').ToList();
string firstWord;
var contentAfterHtml = htmlLines.SkipWhile(line => !line.StartsWith("html", StringComparison.OrdinalIgnoreCase)).Skip(1);
HtmlElement current = root;
//([^\\s=]+)\\s*=\\s*\"(.*?)\ רגקס משודרג
foreach (var line in contentAfterHtml)
{
    firstWord = line.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];
    if (firstWord == "/html")
    {
        break;
    }
    if (firstWord.StartsWith("/"))
    {
        if (current != null && current.Parent != null)
            current = current.Parent;
    }
    else 
    if(HtmlHelper.Instance.HtmlTags.Contains(firstWord)||HtmlHelper.Instance.HtmlVoidTags.Contains(firstWord))
    {
        var rest = line.Substring(firstWord.Length).Trim();

        var elem = new HtmlElement
        {
            Name = firstWord,
            Parent = current,
        };

        var attrMatches = new Regex("([^\\s]*?)=\"(.*?)\"").Matches(rest);
        foreach (Match m in attrMatches)
        {
            var key = m.Groups[1].Value;
            var val = m.Groups[2].Value;
            elem.Attributes.Add(new HtmlSerializer.Attribute { Key = key, Value = val });

            if (key.Equals("id", StringComparison.OrdinalIgnoreCase))
                elem.Id = val;

            if (key.Equals("class", StringComparison.OrdinalIgnoreCase))
                elem.Classes = val.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
        }

        var isExplicitSelfClosing = rest.EndsWith("/") || HtmlHelper.Instance.HtmlVoidTags.Contains(firstWord);

        if (current != null)
            current.Children.Add(elem);

        if (!isExplicitSelfClosing)
        {
            current = elem;
        }

    }
    else
    {
        var text = line.Trim();
        if (!string.IsNullOrEmpty(text))
        {
            if (current != null)
            {
                current.InnerHtml = string.IsNullOrEmpty(current.InnerHtml)? text : current.InnerHtml + " " + text;
            }
        }
    }

}
var r=root.FindBySelector(Selector.Parse("html nav"));
foreach (var item in r)
{
    Console.WriteLine(item);
}
async Task<string> Load(string url)
{
    HttpClient client = new HttpClient();
    var response = await client.GetAsync(url);
    var html = await response.Content.ReadAsStringAsync();
    return html;
}



