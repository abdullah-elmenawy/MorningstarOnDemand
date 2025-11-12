using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("Logout")]
    public class Logout
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

    }
}