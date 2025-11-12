using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("UploadPrivateListResponse")]
    public class UploadPrivateListResponse
    {
        [XmlElement("UploadPrivateListResult")]
        public bool Uploadprivatelistresult { get; set; }

    }
}