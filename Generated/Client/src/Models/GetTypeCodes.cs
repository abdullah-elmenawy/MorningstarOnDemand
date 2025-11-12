using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetTypeCodes")]
    public class GetTypeCodes
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

        [XmlElement("TypeValue")]
        public string Typevalue { get; set; }

        [XmlElement("TypeCode")]
        public string Typecode { get; set; }

    }
}