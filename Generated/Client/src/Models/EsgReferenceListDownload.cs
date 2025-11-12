using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("EsgReferenceListDownload")]
    public class EsgReferenceListDownload
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

    }
}