using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using ClockWorkLogger;
using TechnoPro.Common.ICore.Authentication;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Authentication.ADFS;
using TechnoPro.Common.Security.Saml;

namespace TechnoPro.Common.Core.AuthenticationADFS
{
	// Token: 0x02000002 RID: 2
	public class ADFS2AuthManager : IADFSAuthManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public AdfsParameters Parameters { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002061 File Offset: 0x00000261
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002069 File Offset: 0x00000269
		public OperationContext OpContext { get; set; }

		// Token: 0x06000005 RID: 5 RVA: 0x00002074 File Offset: 0x00000274
		public bool ValidateToken(string token, out ClaimsPrincipal claimsPrincipal)
		{
			bool flag = string.IsNullOrEmpty(token);
			bool flag2;
			if (flag)
			{
				CWLogger.Logger.Warn("ADFS2AuthManager:ValdiateToken:token is null or empty - skipping...");
				claimsPrincipal = null;
				flag2 = false;
			}
			else
			{
				CWLogger.Logger.Debug("ADFSAuthManager:ValidateToken:token={0}", token);
				string text = "";
				try
				{
					text = ADFS2AuthManager.Base64Decode(token);
				}
				catch (Exception ex)
				{
					CWLogger.Logger.Warn("ADFS2AuthManager:ValidateToken:Error (ignored) base 64 decoding:token={0}:err={1}", token ?? "NULL", ex.ToString());
					text = token;
				}
				CWLogger.Logger.Debug("ADFSAuthManager:ValidateToken:samlResponseXml={0}", text ?? "NULL");
				SecurityTokenElement securityTokenElement = new SecurityTokenElement
				{
					Name = this.Parameters.IssuerName,
					UriToken = new Uri(this.Parameters.UriToken),
					StoreLocation = this.Parameters.StoreLocation,
					StoreName = this.Parameters.StoreName,
					FindType = X509FindType.FindByThumbprint,
					FindValue = this.Parameters.CertificateThumbprint
				};
				Saml2Response saml2Response = new Saml2Response();
				saml2Response.ReadXml(text, securityTokenElement);
				SamlResponseStatusCode? samlResponseStatusCode = saml2Response.StatusCode;
				bool flag3;
				if (samlResponseStatusCode != null)
				{
					samlResponseStatusCode = saml2Response.StatusCode;
					flag3 = samlResponseStatusCode.Value > SamlResponseStatusCode.Success;
				}
				else
				{
					flag3 = true;
				}
				bool flag4 = flag3;
				if (flag4)
				{
					claimsPrincipal = null;
					CWLogger logger = CWLogger.Logger;
					string text2 = "ADFS2AuthManager::ValidateToken: ";
					samlResponseStatusCode = saml2Response.StatusCode;
					logger.Error(text2 + (((samlResponseStatusCode != null) ? samlResponseStatusCode.GetValueOrDefault().ToString() : null) ?? "NULL"));
					flag2 = false;
				}
				else
				{
					IDictionary<string, string> claims = saml2Response.GetClaims();
					claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(claims.Select<KeyValuePair<string, string>, Claim>((KeyValuePair<string, string> c) => new Claim(c.Key, c.Value))));
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002258 File Offset: 0x00000458
		public string GetSamlResponseFromSamlArtifact(string samlArt, string relyingPartyId, CertificateLocation privateSigningCertLocation, string artifactResolutionServiceUri)
		{
			bool flag = string.IsNullOrEmpty(samlArt);
			string text;
			if (flag)
			{
				text = null;
			}
			else
			{
				string id = "_" + Guid.NewGuid().ToString();
				string artifact = Uri.UnescapeDataString(samlArt);
				string artifactResolveSoap = string.Concat(new string[]
				{
					"<samlp:ArtifactResolve xmlns:samlp=\"urn:oasis:names:tc:SAML:2.0:protocol\"\r\nxmlns:saml=\"urn:oasis:names:tc:SAML:2.0:assertion\"\r\nID=\"",
					id,
					"\"\r\nVersion=\"2.0\"\r\nIssueInstant=\"",
					DateTime.Now.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fff'Z'"),
					"\">\r\n<saml:Issuer>",
					relyingPartyId,
					"</saml:Issuer>\r\n\r\n<samlp:Artifact>",
					artifact,
					"</samlp:Artifact>\r\n</samlp:ArtifactResolve>"
				});
				text = Task.Run<string>(() => ADFS2AuthManager.ConsumeArtifactRequest(artifact, id, artifactResolveSoap, privateSigningCertLocation, artifactResolutionServiceUri)).Result;
			}
			return text;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000233C File Offset: 0x0000053C
		private static string Base64Decode(string base64EncodedData)
		{
			byte[] array = Convert.FromBase64String(base64EncodedData);
			return Encoding.UTF8.GetString(array);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002360 File Offset: 0x00000560
		private static X509Certificate2 LoadCert(StoreLocation storeLocation, StoreName storeName, X509FindType findType, string findValue)
		{
			string text = (findValue ?? "").Trim().ToUpper();
			X509Store x509Store = new X509Store(storeName, storeLocation);
			x509Store.Open(OpenFlags.OpenExistingOnly);
			X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(findType, text, false);
			return (x509Certificate2Collection.Count > 0) ? x509Certificate2Collection[0] : null;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000023BC File Offset: 0x000005BC
		private static string SignArtifactResolve(string artifactResolveBody, X509Certificate2 certificate, string referenceUri)
		{
			bool flag = artifactResolveBody == null || certificate == null;
			if (flag)
			{
				throw new ArgumentNullException();
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(artifactResolveBody);
			SignedXml signedXml = new SignedXml(xmlDocument);
			signedXml.SigningKey = certificate.PrivateKey;
			signedXml.SignedInfo.CanonicalizationMethod = "http://www.w3.org/2001/10/xml-exc-c14n#";
			Reference reference = new Reference();
			reference.Uri = referenceUri;
			XmlDsigEnvelopedSignatureTransform xmlDsigEnvelopedSignatureTransform = new XmlDsigEnvelopedSignatureTransform(true);
			reference.AddTransform(xmlDsigEnvelopedSignatureTransform);
			reference.AddTransform(new XmlDsigExcC14NTransform
			{
				Algorithm = "http://www.w3.org/2001/10/xml-exc-c14n#"
			});
			signedXml.AddReference(reference);
			signedXml.ComputeSignature();
			XmlElement xml = signedXml.GetXml();
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("samlp", "urn:oasis:names:tc:SAML:2.0:protocol");
			XmlNode xmlNode = null;
			try
			{
				xmlNode = xmlDocument.DocumentElement.SelectSingleNode("//samlp:Artifact", xmlNamespaceManager);
			}
			catch
			{
			}
			bool flag2 = xmlNode == null;
			if (flag2)
			{
				XmlNode xmlNode2 = xmlDocument.DocumentElement.ChildNodes[xmlDocument.DocumentElement.ChildNodes.Count - 1];
				xmlDocument.DocumentElement.InsertBefore(xmlDocument.ImportNode(xml, true), xmlNode2);
			}
			else
			{
				xmlDocument.DocumentElement.InsertBefore(xmlDocument.ImportNode(xml, true), xmlNode);
			}
			return ADFS2AuthManager.CreateSoapEnvelope(xmlDocument.OuterXml);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002528 File Offset: 0x00000728
		private static string CreateSoapEnvelope(string soapBodyContent)
		{
			bool flag = string.IsNullOrEmpty(soapBodyContent);
			if (flag)
			{
				throw new ArgumentNullException();
			}
			return string.Format("<s:Envelope xmlns:s=\"http://schemas.xmlsoap.org/soap/envelope/\"><s:Body>{0}</s:Body></s:Envelope>", soapBodyContent);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002558 File Offset: 0x00000758
		private static async Task<string> ConsumeArtifactRequest(string artifact, string id, string artifactResolveSoap, CertificateLocation privateSigningCertLocation, string artifactResolutionServiceUri)
		{
			X509Certificate2 cert = ADFS2AuthManager.LoadCert(privateSigningCertLocation.StoreLocation, privateSigningCertLocation.StoreName, privateSigningCertLocation.FindType, privateSigningCertLocation.FindValue);
			CWLogger.Logger.Debug("ADFSAuthManager:ConsumeArtifactRequest:artificat={0}:id={1}:artifactResolveSoap={2}:cert={3}", new object[]
			{
				artifact ?? "NULL",
				id ?? "NULL",
				artifactResolveSoap ?? "NULL",
				(cert == null) ? "NULL" : cert.FriendlyName
			});
			string soap = ADFS2AuthManager.SignArtifactResolve(artifactResolveSoap, cert, "#" + id);
			CWLogger.Logger.Debug("ADFSAuthManager:ConsumeArtifactRequest:SignedSoap:soap={0}", soap ?? "NULL");
			HttpClient httpClient = new HttpClient();
			HttpContent httpContent = new StringContent(soap);
			HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Post, artifactResolutionServiceUri)
			{
				Headers = { { "SOAPAction", "" } },
				Method = HttpMethod.Post,
				Content = httpContent,
				Content = 
				{
					Headers = 
					{
						ContentType = MediaTypeHeaderValue.Parse("text/xml; charset=utf-8")
					}
				}
			});
			HttpResponseMessage response = httpResponseMessage;
			httpResponseMessage = null;
			string text = await response.Content.ReadAsStringAsync();
			string x = text;
			text = null;
			CWLogger.Logger.Debug("Got response");
			return x;
		}
	}
}
