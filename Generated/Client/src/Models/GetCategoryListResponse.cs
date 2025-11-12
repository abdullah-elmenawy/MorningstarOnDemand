using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetCategoryListResponse")]
    public class GetCategoryListResponse
    {
        [XmlElement("GetCategoryListResult")]
        public string Getcategorylistresult { get; set; }

    }
}