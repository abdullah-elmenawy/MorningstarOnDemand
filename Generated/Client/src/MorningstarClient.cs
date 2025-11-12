using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using MorningstarClientLib.Models;

namespace MorningstarClientLib
{
    public class MorningstarClient : IDisposable
    {
        private readonly HttpClient _http;
        private readonly string _endpoint = "http://tempuri.org/";
        private readonly string _targetNamespace = "http://tempuri.org/";

        public MorningstarClient(HttpClient http = null, string endpoint = null)
        {
            _http = http ?? new HttpClient();
            if(!string.IsNullOrEmpty(endpoint)) _endpoint = endpoint;
        }

        public void Dispose() { _http?.Dispose(); }

        private async Task<XDocument> SendAsync(string action, XDocument innerRequest)
        {
            var soapNs = "http://schemas.xmlsoap.org/soap/envelope/";
            var env = new XDocument(new XDeclaration("1.0","utf-8","yes"),
                new XElement(XName.Get("Envelope", soapNs),
                    new XAttribute(XNamespace.Xmlns + "soap", soapNs),
                    new XAttribute(XNamespace.Xmlns + "tns", _targetNamespace),
                    new XElement(XName.Get("Body", soapNs), innerRequest.Root)
                )
            );
            var content = new StringContent(env.ToString(), Encoding.UTF8, "text/xml");
            using var req = new HttpRequestMessage(HttpMethod.Post, _endpoint);
            req.Content = content;
            req.Headers.Add("SOAPAction", $"\"{_targetNamespace}{action}\"");
            using var resp = await _http.SendAsync(req).ConfigureAwait(false);
            resp.EnsureSuccessStatusCode();
            var s = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
            return XDocument.Parse(s);
        }

        public async Task<XDocument> LoginAsync(XDocument request) => await SendAsync("Login", request);

        public async Task<LoginResponse> LoginAsync(Login requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("Login", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="LoginResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(LoginResponse));
            using var rdr = body.CreateReader();
            var obj = (LoginResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetClientIdAsync(XDocument request) => await SendAsync("GetClientId", request);

        public async Task<GetClientIdResponse> GetClientIdAsync(GetClientId requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetClientId", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetClientIdResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetClientIdResponse));
            using var rdr = body.CreateReader();
            var obj = (GetClientIdResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> LoginAndGetClientIdAsync(XDocument request) => await SendAsync("LoginAndGetClientId", request);

        public async Task<LoginAndGetClientIdResponse> LoginAndGetClientIdAsync(LoginAndGetClientId requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("LoginAndGetClientId", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="LoginAndGetClientIdResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(LoginAndGetClientIdResponse));
            using var rdr = body.CreateReader();
            var obj = (LoginAndGetClientIdResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> LogoutAsync(XDocument request) => await SendAsync("Logout", request);

        public async Task<LogoutResponse> LogoutAsync(Logout requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("Logout", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="LogoutResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(LogoutResponse));
            using var rdr = body.CreateReader();
            var obj = (LogoutResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetInvestmentDataAsync(XDocument request) => await SendAsync("GetInvestmentData", request);

        public async Task<GetInvestmentDataResponse> GetInvestmentDataAsync(GetInvestmentData requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetInvestmentData", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetInvestmentDataResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetInvestmentDataResponse));
            using var rdr = body.CreateReader();
            var obj = (GetInvestmentDataResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> DataOutputAsync(XDocument request) => await SendAsync("DataOutput", request);

        public async Task<DataOutputResponse> DataOutputAsync(DataOutput requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("DataOutput", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="DataOutputResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(DataOutputResponse));
            using var rdr = body.CreateReader();
            var obj = (DataOutputResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetUniverseXMLAsync(XDocument request) => await SendAsync("GetUniverseXML", request);

        public async Task<GetUniverseXMLResponse> GetUniverseXMLAsync(GetUniverseXML requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetUniverseXML", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetUniverseXMLResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetUniverseXMLResponse));
            using var rdr = body.CreateReader();
            var obj = (GetUniverseXMLResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetInvestmentData_ContentAsync(XDocument request) => await SendAsync("GetInvestmentData_Content", request);

        public async Task<GetInvestmentData_ContentResponse> GetInvestmentData_ContentAsync(GetInvestmentData_Content requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetInvestmentData_Content", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetInvestmentData_ContentResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetInvestmentData_ContentResponse));
            using var rdr = body.CreateReader();
            var obj = (GetInvestmentData_ContentResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetInvestmentData_ContentV2Async(XDocument request) => await SendAsync("GetInvestmentData_ContentV2", request);

        public async Task<GetInvestmentData_ContentV2Response> GetInvestmentData_ContentV2Async(GetInvestmentData_ContentV2 requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetInvestmentData_ContentV2", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetInvestmentData_ContentV2Response");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetInvestmentData_ContentV2Response));
            using var rdr = body.CreateReader();
            var obj = (GetInvestmentData_ContentV2Response)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetFundListAsync(XDocument request) => await SendAsync("GetFundList", request);

        public async Task<GetFundListResponse> GetFundListAsync(GetFundList requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetFundList", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetFundListResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetFundListResponse));
            using var rdr = body.CreateReader();
            var obj = (GetFundListResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetFundListV2Async(XDocument request) => await SendAsync("GetFundListV2", request);

        public async Task<GetFundListV2Response> GetFundListV2Async(GetFundListV2 requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetFundListV2", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetFundListV2Response");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetFundListV2Response));
            using var rdr = body.CreateReader();
            var obj = (GetFundListV2Response)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetFundList_CacheFilesAsync(XDocument request) => await SendAsync("GetFundList_CacheFiles", request);

        public async Task<GetFundList_CacheFilesResponse> GetFundList_CacheFilesAsync(GetFundList_CacheFiles requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetFundList_CacheFiles", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetFundList_CacheFilesResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetFundList_CacheFilesResponse));
            using var rdr = body.CreateReader();
            var obj = (GetFundList_CacheFilesResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetCategoryListAsync(XDocument request) => await SendAsync("GetCategoryList", request);

        public async Task<GetCategoryListResponse> GetCategoryListAsync(GetCategoryList requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetCategoryList", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetCategoryListResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetCategoryListResponse));
            using var rdr = body.CreateReader();
            var obj = (GetCategoryListResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetIndexListAsync(XDocument request) => await SendAsync("GetIndexList", request);

        public async Task<GetIndexListResponse> GetIndexListAsync(GetIndexList requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetIndexList", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetIndexListResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetIndexListResponse));
            using var rdr = body.CreateReader();
            var obj = (GetIndexListResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetTypeCodesAsync(XDocument request) => await SendAsync("GetTypeCodes", request);

        public async Task<GetTypeCodesResponse> GetTypeCodesAsync(GetTypeCodes requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetTypeCodes", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetTypeCodesResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetTypeCodesResponse));
            using var rdr = body.CreateReader();
            var obj = (GetTypeCodesResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetDataPointDefinitionsAsync(XDocument request) => await SendAsync("GetDataPointDefinitions", request);

        public async Task<GetDataPointDefinitionsResponse> GetDataPointDefinitionsAsync(GetDataPointDefinitions requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetDataPointDefinitions", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetDataPointDefinitionsResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetDataPointDefinitionsResponse));
            using var rdr = body.CreateReader();
            var obj = (GetDataPointDefinitionsResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetSubAccountListAsync(XDocument request) => await SendAsync("GetSubAccountList", request);

        public async Task<GetSubAccountListResponse> GetSubAccountListAsync(GetSubAccountList requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetSubAccountList", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetSubAccountListResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetSubAccountListResponse));
            using var rdr = body.CreateReader();
            var obj = (GetSubAccountListResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetHistoryDataAsync(XDocument request) => await SendAsync("GetHistoryData", request);

        public async Task<GetHistoryDataResponse> GetHistoryDataAsync(GetHistoryData requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetHistoryData", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetHistoryDataResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetHistoryDataResponse));
            using var rdr = body.CreateReader();
            var obj = (GetHistoryDataResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetFileListForRTPPAsync(XDocument request) => await SendAsync("GetFileListForRTPP", request);

        public async Task<GetFileListForRTPPResponse> GetFileListForRTPPAsync(GetFileListForRTPP requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetFileListForRTPP", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetFileListForRTPPResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetFileListForRTPPResponse));
            using var rdr = body.CreateReader();
            var obj = (GetFileListForRTPPResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetMasterListFilesAsync(XDocument request) => await SendAsync("GetMasterListFiles", request);

        public async Task<GetMasterListFilesResponse> GetMasterListFilesAsync(GetMasterListFiles requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetMasterListFiles", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetMasterListFilesResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetMasterListFilesResponse));
            using var rdr = body.CreateReader();
            var obj = (GetMasterListFilesResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetFileListForRipsAsync(XDocument request) => await SendAsync("GetFileListForRips", request);

        public async Task<GetFileListForRipsResponse> GetFileListForRipsAsync(GetFileListForRips requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetFileListForRips", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetFileListForRipsResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetFileListForRipsResponse));
            using var rdr = body.CreateReader();
            var obj = (GetFileListForRipsResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetFileListForDRAsync(XDocument request) => await SendAsync("GetFileListForDR", request);

        public async Task<GetFileListForDRResponse> GetFileListForDRAsync(GetFileListForDR requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetFileListForDR", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetFileListForDRResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetFileListForDRResponse));
            using var rdr = body.CreateReader();
            var obj = (GetFileListForDRResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetFileListForNewDRAsync(XDocument request) => await SendAsync("GetFileListForNewDR", request);

        public async Task<GetFileListForNewDRResponse> GetFileListForNewDRAsync(GetFileListForNewDR requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetFileListForNewDR", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetFileListForNewDRResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetFileListForNewDRResponse));
            using var rdr = body.CreateReader();
            var obj = (GetFileListForNewDRResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetFileListForMEPAsync(XDocument request) => await SendAsync("GetFileListForMEP", request);

        public async Task<GetFileListForMEPResponse> GetFileListForMEPAsync(GetFileListForMEP requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetFileListForMEP", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetFileListForMEPResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetFileListForMEPResponse));
            using var rdr = body.CreateReader();
            var obj = (GetFileListForMEPResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetRealTimePricePackageListAsync(XDocument request) => await SendAsync("GetRealTimePricePackageList", request);

        public async Task<GetRealTimePricePackageListResponse> GetRealTimePricePackageListAsync(GetRealTimePricePackageList requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetRealTimePricePackageList", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetRealTimePricePackageListResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetRealTimePricePackageListResponse));
            using var rdr = body.CreateReader();
            var obj = (GetRealTimePricePackageListResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GettReInvestedPricePackageListAsync(XDocument request) => await SendAsync("GettReInvestedPricePackageList", request);

        public async Task<GettReInvestedPricePackageListResponse> GettReInvestedPricePackageListAsync(GettReInvestedPricePackageList requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GettReInvestedPricePackageList", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GettReInvestedPricePackageListResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GettReInvestedPricePackageListResponse));
            using var rdr = body.CreateReader();
            var obj = (GettReInvestedPricePackageListResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetPrivateListAsync(XDocument request) => await SendAsync("GetPrivateList", request);

        public async Task<GetPrivateListResponse> GetPrivateListAsync(GetPrivateList requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetPrivateList", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetPrivateListResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetPrivateListResponse));
            using var rdr = body.CreateReader();
            var obj = (GetPrivateListResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetPrivateListExAsync(XDocument request) => await SendAsync("GetPrivateListEx", request);

        public async Task<GetPrivateListExResponse> GetPrivateListExAsync(GetPrivateListEx requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetPrivateListEx", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetPrivateListExResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetPrivateListExResponse));
            using var rdr = body.CreateReader();
            var obj = (GetPrivateListExResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetDailyProductionFileInfoAsync(XDocument request) => await SendAsync("GetDailyProductionFileInfo", request);

        public async Task<GetDailyProductionFileInfoResponse> GetDailyProductionFileInfoAsync(GetDailyProductionFileInfo requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetDailyProductionFileInfo", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetDailyProductionFileInfoResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetDailyProductionFileInfoResponse));
            using var rdr = body.CreateReader();
            var obj = (GetDailyProductionFileInfoResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> EsgReferenceListUploadAsync(XDocument request) => await SendAsync("EsgReferenceListUpload", request);

        public async Task<EsgReferenceListUploadResponse> EsgReferenceListUploadAsync(EsgReferenceListUpload requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("EsgReferenceListUpload", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="EsgReferenceListUploadResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(EsgReferenceListUploadResponse));
            using var rdr = body.CreateReader();
            var obj = (EsgReferenceListUploadResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> EsgReferenceListDownloadAsync(XDocument request) => await SendAsync("EsgReferenceListDownload", request);

        public async Task<EsgReferenceListDownloadResponse> EsgReferenceListDownloadAsync(EsgReferenceListDownload requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("EsgReferenceListDownload", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="EsgReferenceListDownloadResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(EsgReferenceListDownloadResponse));
            using var rdr = body.CreateReader();
            var obj = (EsgReferenceListDownloadResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> EsgReferenceListStatusCheckAsync(XDocument request) => await SendAsync("EsgReferenceListStatusCheck", request);

        public async Task<EsgReferenceListStatusCheckResponse> EsgReferenceListStatusCheckAsync(EsgReferenceListStatusCheck requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("EsgReferenceListStatusCheck", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="EsgReferenceListStatusCheckResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(EsgReferenceListStatusCheckResponse));
            using var rdr = body.CreateReader();
            var obj = (EsgReferenceListStatusCheckResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> UploadPrivateListAsync(XDocument request) => await SendAsync("UploadPrivateList", request);

        public async Task<UploadPrivateListResponse> UploadPrivateListAsync(UploadPrivateList requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("UploadPrivateList", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="UploadPrivateListResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(UploadPrivateListResponse));
            using var rdr = body.CreateReader();
            var obj = (UploadPrivateListResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> UploadPrivateListExAsync(XDocument request) => await SendAsync("UploadPrivateListEx", request);

        public async Task<UploadPrivateListExResponse> UploadPrivateListExAsync(UploadPrivateListEx requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("UploadPrivateListEx", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="UploadPrivateListExResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(UploadPrivateListExResponse));
            using var rdr = body.CreateReader();
            var obj = (UploadPrivateListExResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> RefreshPrivateListAsync(XDocument request) => await SendAsync("RefreshPrivateList", request);

        public async Task<RefreshPrivateListResponse> RefreshPrivateListAsync(RefreshPrivateList requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("RefreshPrivateList", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="RefreshPrivateListResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(RefreshPrivateListResponse));
            using var rdr = body.CreateReader();
            var obj = (RefreshPrivateListResponse)serializer.Deserialize(rdr);
            return obj;
        }

        public async Task<XDocument> GetDocumentsAsync(XDocument request) => await SendAsync("GetDocuments", request);

        public async Task<GetDocumentsResponse> GetDocumentsAsync(GetDocuments requestObj)
        {
            // Serialize to XML
            var ns = new XmlSerializerNamespaces();
            ns.Add(string.Empty, _targetNamespace);
            var xs = new XmlSerializer(requestObj.GetType());
            var sb = new System.Text.StringBuilder();
            using (var sw = new System.IO.StringWriter(sb)) { xs.Serialize(sw, requestObj, ns); }
            var doc = XDocument.Parse(sb.ToString());
            var resp = await SendAsync("GetDocuments", doc);
            // Extract body and deserialize
            var body = resp.Root.Descendants().FirstOrDefault(e=>e.Name.LocalName=="GetDocumentsResponse");
            if(body==null) return default;
            var serializer = new XmlSerializer(typeof(GetDocumentsResponse));
            using var rdr = body.CreateReader();
            var obj = (GetDocumentsResponse)serializer.Deserialize(rdr);
            return obj;
        }

    }
}