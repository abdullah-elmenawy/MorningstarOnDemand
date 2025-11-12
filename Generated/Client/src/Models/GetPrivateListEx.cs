using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetPrivateListEx")]
    public class GetPrivateListEx
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

    }
}