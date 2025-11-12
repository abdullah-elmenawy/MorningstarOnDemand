using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetDataPointDefinitions")]
    public class GetDataPointDefinitions
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

        [XmlElement("Definition")]
        public string Definition { get; set; }

    }
}