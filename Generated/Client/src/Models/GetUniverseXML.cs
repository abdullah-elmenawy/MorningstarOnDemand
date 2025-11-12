using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetUniverseXML")]
    public class GetUniverseXML
    {
        [XmlElement("Parameters")]
        public string Parameters { get; set; }

        [XmlElement("ClientId")]
        public string Clientid { get; set; }

    }
}