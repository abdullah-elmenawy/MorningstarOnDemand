using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetRealTimePricePackageList")]
    public class GetRealTimePricePackageList
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

        [XmlElement("StartDate")]
        public string Startdate { get; set; }

        [XmlElement("EndDate")]
        public string Enddate { get; set; }

    }
}