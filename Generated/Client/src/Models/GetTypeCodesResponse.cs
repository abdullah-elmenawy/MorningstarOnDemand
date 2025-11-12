using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetTypeCodesResponse")]
    public class GetTypeCodesResponse
    {
        [XmlElement("GetTypeCodesResult")]
        public string Gettypecodesresult { get; set; }

    }
}