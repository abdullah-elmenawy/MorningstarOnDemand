using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetDocumentsResponse")]
    public class GetDocumentsResponse
    {
        [XmlElement("GetDocumentsResult")]
        public string Getdocumentsresult { get; set; }

    }
}