using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetInvestmentData")]
    public class GetInvestmentData
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

        [XmlElement("investmentId")]
        public string Investmentid { get; set; }

        [XmlElement("currency")]
        public string Currency { get; set; }

    }
}