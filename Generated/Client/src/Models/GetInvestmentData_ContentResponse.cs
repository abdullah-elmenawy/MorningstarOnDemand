using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetInvestmentData_ContentResponse")]
    public class GetInvestmentData_ContentResponse
    {
        [XmlElement("GetInvestmentData_ContentResult")]
        public string GetinvestmentdataContentresult { get; set; }

    }
}