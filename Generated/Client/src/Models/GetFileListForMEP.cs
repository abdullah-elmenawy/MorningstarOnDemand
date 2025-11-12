using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetFileListForMEP")]
    public class GetFileListForMEP
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

    }
}