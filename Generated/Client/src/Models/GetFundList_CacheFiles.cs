using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetFundList_CacheFiles")]
    public class GetFundList_CacheFiles
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

        [XmlElement("RegionId")]
        public string Regionid { get; set; }

        [XmlElement("CountryId")]
        public string Countryid { get; set; }

        [XmlElement("LegalStructureId")]
        public string Legalstructureid { get; set; }

        [XmlElement("StartDate")]
        public string Startdate { get; set; }

        [XmlElement("EndDate")]
        public string Enddate { get; set; }

        [XmlElement("isOldestShareClass")]
        public bool Isoldestshareclass { get; set; }

        [XmlElement("isOffshore")]
        public bool Isoffshore { get; set; }

        [XmlElement("isSearchInPrivateList")]
        public bool Issearchinprivatelist { get; set; }

        [XmlElement("isZipped")]
        public bool Iszipped { get; set; }

    }
}