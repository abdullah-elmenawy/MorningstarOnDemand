using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetPrivateListExResponse")]
    public class GetPrivateListExResponse
    {
        [XmlElement("GetPrivateListExResult")]
        public string Getprivatelistexresult { get; set; }

    }
}