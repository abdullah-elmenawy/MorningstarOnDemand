using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetFileListForRipsResponse")]
    public class GetFileListForRipsResponse
    {
        [XmlElement("GetFileListForRipsResult")]
        public string Getfilelistforripsresult { get; set; }

    }
}