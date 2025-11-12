using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GettReInvestedPricePackageListResponse")]
    public class GettReInvestedPricePackageListResponse
    {
        [XmlElement("GettReInvestedPricePackageListResult")]
        public string Gettreinvestedpricepackagelistresult { get; set; }

    }
}