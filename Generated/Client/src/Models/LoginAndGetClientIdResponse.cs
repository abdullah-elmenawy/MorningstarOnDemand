using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("LoginAndGetClientIdResponse")]
    public class LoginAndGetClientIdResponse
    {
        [XmlElement("LoginAndGetClientIdResult")]
        public string Loginandgetclientidresult { get; set; }

    }
}