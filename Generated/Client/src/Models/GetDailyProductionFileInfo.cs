using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetDailyProductionFileInfo")]
    public class GetDailyProductionFileInfo
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

        [XmlElement("packageType")]
        public DailyProductionPackageType Packagetype { get; set; }

        [XmlElement("fileId")]
        public int Fileid { get; set; }

    }
}