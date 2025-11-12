using System;
using System.Threading.Tasks;
using System.Xml.Linq;
using MorningstarClientLib;
using MorningstarClientLib.Models;

class Program
{
    static async Task Main()
    {
        using var client = new MorningstarClient();
        // Example: call GetFundList by building the request XML manually
        var ns = "http://tempuri.org/";
        var inner = new XDocument(
            new XElement(XName.Get("GetFundList", ns),
                new XElement("ClientId", "your-client-id"),
                new XElement("CountryCode", "US")
            )
        );
        var resp = await client.GetFundListAsync(inner);
        Console.WriteLine(resp);
    }
}
