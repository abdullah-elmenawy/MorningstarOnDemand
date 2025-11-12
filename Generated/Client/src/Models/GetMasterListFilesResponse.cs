using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("GetMasterListFilesResponse")]
    public class GetMasterListFilesResponse
    {
        [XmlElement("GetMasterListFilesResult")]
        public string Getmasterlistfilesresult { get; set; }

    }
}