using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetMasterListFiles")]
    public class GetMasterListFiles
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

    }
}