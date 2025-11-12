using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetPrivateListResponse")]
    public class GetPrivateListResponse
    {
        [XmlElement("GetPrivateListResult")]
        public string Getprivatelistresult { get; set; }

    }
}