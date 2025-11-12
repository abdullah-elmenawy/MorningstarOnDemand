using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetClientIdResponse")]
    public class GetClientIdResponse
    {
        [XmlElement("GetClientIdResult")]
        public string Getclientidresult { get; set; }

    }
}