using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetInvestmentData_Content")]
    public class GetInvestmentData_Content
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

        [XmlElement("investmentId")]
        public string Investmentid { get; set; }

        [XmlElement("currency")]
        public string Currency { get; set; }

        [XmlElement("content")]
        public string Content { get; set; }

    }
}