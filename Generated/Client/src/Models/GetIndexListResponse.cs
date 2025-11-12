using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetIndexListResponse")]
    public class GetIndexListResponse
    {
        [XmlElement("GetIndexListResult")]
        public string Getindexlistresult { get; set; }

    }
}