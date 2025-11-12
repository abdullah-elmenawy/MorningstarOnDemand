using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetUniverseXMLResponse")]
    public class GetUniverseXMLResponse
    {
        [XmlElement("GetUniverseXMLResult")]
        public string Getuniversexmlresult { get; set; }

    }
}