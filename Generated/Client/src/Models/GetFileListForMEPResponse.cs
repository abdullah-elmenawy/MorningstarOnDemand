using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetFileListForMEPResponse")]
    public class GetFileListForMEPResponse
    {
        [XmlElement("GetFileListForMEPResult")]
        public string Getfilelistformepresult { get; set; }

    }
}