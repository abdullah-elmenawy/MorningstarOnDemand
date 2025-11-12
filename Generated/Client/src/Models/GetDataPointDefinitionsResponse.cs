using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetDataPointDefinitionsResponse")]
    public class GetDataPointDefinitionsResponse
    {
        [XmlElement("GetDataPointDefinitionsResult")]
        public string Getdatapointdefinitionsresult { get; set; }

    }
}