using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetHistoryData")]
    public class GetHistoryData
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

        [XmlElement("DataType")]
        public string Datatype { get; set; }

        [XmlElement("FundShareClassId")]
        public string Fundshareclassid { get; set; }

        [XmlElement("PerformanceId")]
        public string Performanceid { get; set; }

        [XmlElement("StartDate")]
        public DateTime Startdate { get; set; }

        [XmlElement("EndDate")]
        public DateTime Enddate { get; set; }

        [XmlElement("PriceTypeId")]
        public int Pricetypeid { get; set; }

    }
}