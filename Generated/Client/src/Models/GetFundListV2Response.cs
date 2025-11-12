using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetFundListV2Response")]
    public class GetFundListV2Response
    {
        [XmlElement("GetFundListV2Result")]
        public string Getfundlistv2Result { get; set; }

    }
}