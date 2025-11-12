using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("DataOutputResponse")]
    public class DataOutputResponse
    {
        [XmlElement("DataOutputResult")]
        public string Dataoutputresult { get; set; }

    }
}