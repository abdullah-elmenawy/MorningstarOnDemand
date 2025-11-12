using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetFundList_CacheFilesResponse")]
    public class GetFundList_CacheFilesResponse
    {
        [XmlElement("GetFundList_CacheFilesResult")]
        public base64Binary GetfundlistCachefilesresult { get; set; }

        [XmlElement("fileName")]
        public string Filename { get; set; }

    }
}