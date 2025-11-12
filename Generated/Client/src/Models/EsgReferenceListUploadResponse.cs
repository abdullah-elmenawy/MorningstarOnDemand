using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("EsgReferenceListUploadResponse")]
    public class EsgReferenceListUploadResponse
    {
        [XmlElement("EsgReferenceListUploadResult")]
        public string Esgreferencelistuploadresult { get; set; }

    }
}