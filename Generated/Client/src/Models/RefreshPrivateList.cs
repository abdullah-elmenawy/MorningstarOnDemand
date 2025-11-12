using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("RefreshPrivateList")]
    public class RefreshPrivateList
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

    }
}