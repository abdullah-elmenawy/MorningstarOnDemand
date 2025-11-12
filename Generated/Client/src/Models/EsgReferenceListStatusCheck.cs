using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("EsgReferenceListStatusCheck")]
    public class EsgReferenceListStatusCheck
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

    }
}