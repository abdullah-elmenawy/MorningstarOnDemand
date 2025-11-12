using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetRealTimePricePackageListResponse")]
    public class GetRealTimePricePackageListResponse
    {
        [XmlElement("GetRealTimePricePackageListResult")]
        public string Getrealtimepricepackagelistresult { get; set; }

    }
}