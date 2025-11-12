using System;
using System.Xml.Serialization;

namespace MorningstarClientLib.Models
{
    [Serializable]
    [XmlRoot("LoginResponse")]
    public class LoginResponse
    {
        [XmlElement("LoginResult")]
        public bool Loginresult { get; set; }

    }
}