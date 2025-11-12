using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("UploadPrivateListExResponse")]
    public class UploadPrivateListExResponse
    {
        [XmlElement("UploadPrivateListExResult")]
        public string Uploadprivatelistexresult { get; set; }

    }
}