using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("EsgReferenceListDownloadResponse")]
    public class EsgReferenceListDownloadResponse
    {
        [XmlElement("EsgReferenceListDownloadResult")]
        public string Esgreferencelistdownloadresult { get; set; }

    }
}