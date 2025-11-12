using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetInvestmentData_ContentV2Response")]
    public class GetInvestmentData_ContentV2Response
    {
        [XmlElement("GetInvestmentData_ContentV2Result")]
        public string GetinvestmentdataContentv2Result { get; set; }

    }
}