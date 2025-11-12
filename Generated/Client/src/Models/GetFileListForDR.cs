using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetFileListForDR")]
    public class GetFileListForDR
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

    }
}