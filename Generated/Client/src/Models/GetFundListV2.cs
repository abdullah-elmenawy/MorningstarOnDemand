using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetFundListV2")]
    public class GetFundListV2
    {
        [XmlElement("ClientId")]
        public string Clientid { get; set; }

        [XmlElement("RegionId")]
        public string Regionid { get; set; }

        [XmlElement("CountryId")]
        public string Countryid { get; set; }

        [XmlElement("LegalStructureId")]
        public string Legalstructureid { get; set; }

        [XmlElement("FundShareClassId")]
        public string Fundshareclassid { get; set; }

        [XmlElement("ISIN")]
        public string Isin { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("StartDate")]
        public string Startdate { get; set; }

        [XmlElement("EndDate")]
        public string Enddate { get; set; }

        [XmlElement("isOldestShareClass")]
        public string Isoldestshareclass { get; set; }

        [XmlElement("isOffshore")]
        public string Isoffshore { get; set; }

        [XmlElement("isSearchInPrivateList")]
        public bool Issearchinprivatelist { get; set; }

        [XmlElement("InvestorType")]
        public string Investortype { get; set; }

        [XmlElement("OutputVersion")]
        public string Outputversion { get; set; }

    }
}