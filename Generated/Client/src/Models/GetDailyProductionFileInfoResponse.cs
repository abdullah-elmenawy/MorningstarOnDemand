using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetDailyProductionFileInfoResponse")]
    public class GetDailyProductionFileInfoResponse
    {
        [XmlElement("GetDailyProductionFileInfoResult")]
        public base64Binary Getdailyproductionfileinforesult { get; set; }

        [XmlElement("fileName")]
        public string Filename { get; set; }

    }
}