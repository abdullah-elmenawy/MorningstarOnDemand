using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetFileListForDRResponse")]
    public class GetFileListForDRResponse
    {
        [XmlElement("GetFileListForDRResult")]
        public string Getfilelistfordrresult { get; set; }

    }
}