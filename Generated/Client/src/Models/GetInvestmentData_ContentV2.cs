using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetInvestmentData_ContentV2")]
    public class GetInvestmentData_ContentV2
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

        [XmlElement("investmentId")]
        public string Investmentid { get; set; }

        [XmlElement("currency")]
        public string Currency { get; set; }

        [XmlElement("content")]
        public string Content { get; set; }

        [XmlElement("remove")]
        public string Remove { get; set; }

    }
}