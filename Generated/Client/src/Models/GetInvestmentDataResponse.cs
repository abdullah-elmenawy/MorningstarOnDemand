using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetInvestmentDataResponse")]
    public class GetInvestmentDataResponse
    {
        [XmlElement("GetInvestmentDataResult")]
        public string Getinvestmentdataresult { get; set; }

    }
}