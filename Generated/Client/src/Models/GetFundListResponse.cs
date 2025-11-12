using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetFundListResponse")]
    public class GetFundListResponse
    {
        [XmlElement("GetFundListResult")]
        public string Getfundlistresult { get; set; }

    }
}