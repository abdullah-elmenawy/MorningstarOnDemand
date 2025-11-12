using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetFileListForRTPP")]
    public class GetFileListForRTPP
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

        [XmlElement("startdate")]
        public string Startdate { get; set; }

        [XmlElement("enddate")]
        public string Enddate { get; set; }

        [XmlElement("type")]
        public string Type { get; set; }

        [XmlElement("region")]
        public string Region { get; set; }

        [XmlElement("productiontype")]
        public string Productiontype { get; set; }

    }
}