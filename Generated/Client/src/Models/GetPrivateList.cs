using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetPrivateList")]
    public class GetPrivateList
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

    }
}