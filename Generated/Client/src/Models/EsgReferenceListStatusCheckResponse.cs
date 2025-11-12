using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("EsgReferenceListStatusCheckResponse")]
    public class EsgReferenceListStatusCheckResponse
    {
        [XmlElement("EsgReferenceListStatusCheckResult")]
        public string Esgreferenceliststatuscheckresult { get; set; }

    }
}