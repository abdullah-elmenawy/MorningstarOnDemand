using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetSubAccountListResponse")]
    public class GetSubAccountListResponse
    {
        [XmlElement("GetSubAccountListResult")]
        public string Getsubaccountlistresult { get; set; }

    }
}