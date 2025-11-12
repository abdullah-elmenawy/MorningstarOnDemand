using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetSubAccountList")]
    public class GetSubAccountList
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("StartDate")]
        public string Startdate { get; set; }

        [XmlElement("EndDate")]
        public string Enddate { get; set; }

    }
}