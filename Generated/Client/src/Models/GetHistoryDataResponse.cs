using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetHistoryDataResponse")]
    public class GetHistoryDataResponse
    {
        [XmlElement("GetHistoryDataResult")]
        public string Gethistorydataresult { get; set; }

    }
}