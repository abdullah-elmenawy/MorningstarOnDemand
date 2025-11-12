using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetFileListForRips")]
    public class GetFileListForRips
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

        [XmlElement("startdate")]
        public string Startdate { get; set; }

        [XmlElement("enddate")]
        public string Enddate { get; set; }

        [XmlElement("region")]
        public string Region { get; set; }

        [XmlElement("productiontype")]
        public string Productiontype { get; set; }

    }
}