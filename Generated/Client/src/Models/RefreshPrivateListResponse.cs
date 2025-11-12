using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("RefreshPrivateListResponse")]
    public class RefreshPrivateListResponse
    {
        [XmlElement("RefreshPrivateListResult")]
        public string Refreshprivatelistresult { get; set; }

    }
}