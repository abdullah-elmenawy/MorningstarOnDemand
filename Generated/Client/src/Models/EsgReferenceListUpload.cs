using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("EsgReferenceListUpload")]
    public class EsgReferenceListUpload
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

        [XmlElement("fileName")]
        public string Filename { get; set; }

        [XmlElement("fs")]
        public base64Binary Fs { get; set; }

    }
}