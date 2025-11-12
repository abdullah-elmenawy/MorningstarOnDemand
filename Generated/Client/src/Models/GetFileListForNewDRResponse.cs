using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetFileListForNewDRResponse")]
    public class GetFileListForNewDRResponse
    {
        [XmlElement("GetFileListForNewDRResult")]
        public string Getfilelistfornewdrresult { get; set; }

    }
}