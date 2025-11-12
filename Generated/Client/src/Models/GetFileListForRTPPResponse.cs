using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetFileListForRTPPResponse")]
    public class GetFileListForRTPPResponse
    {
        [XmlElement("GetFileListForRTPPResult")]
        public string Getfilelistforrtppresult { get; set; }

    }
}