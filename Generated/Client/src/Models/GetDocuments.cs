using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetDocuments")]
    public class GetDocuments
    {
        [XmlElement("Parameters")]
        public string Parameters { get; set; }

        [XmlElement("ClientId")]
        public string Clientid { get; set; }

    }
}