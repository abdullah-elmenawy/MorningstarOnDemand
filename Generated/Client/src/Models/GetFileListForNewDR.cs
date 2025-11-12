using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetFileListForNewDR")]
    public class GetFileListForNewDR
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

    }
}