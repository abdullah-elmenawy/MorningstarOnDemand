using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("UploadPrivateList")]
    public class UploadPrivateList
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

        [XmlElement("flag")]
        public string Flag { get; set; }

        [XmlElement("fileName")]
        public string Filename { get; set; }

        [XmlElement("fs")]
        public base64Binary Fs { get; set; }

    }
}