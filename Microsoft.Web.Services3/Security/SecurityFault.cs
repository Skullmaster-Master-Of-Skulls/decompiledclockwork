using System;
using System.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200019D RID: 413
	[Serializable]
	public class SecurityFault : WseSoapHeaderException
	{
		// Token: 0x06000D1E RID: 3358 RVA: 0x0003B3C4 File Offset: 0x0003A3C4
		public SecurityFault(string message)
			: base(message, SecurityFault.SecurityHeaderCode)
		{
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x0003B3D2 File Offset: 0x0003A3D2
		public SecurityFault(string message, XmlQualifiedName code)
			: base(message, code)
		{
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x0003B3DC File Offset: 0x0003A3DC
		public SecurityFault(string message, XmlQualifiedName code, Exception ex)
			: base(message, code, ex)
		{
		}

		// Token: 0x040007D5 RID: 2005
		public const string FailedAuthenticationMessage = "The security token could not be authenticated or authorized";

		// Token: 0x040007D6 RID: 2006
		public const string FailedCheckMessage = "The signature or decryption was invalid";

		// Token: 0x040007D7 RID: 2007
		public const string InvalidSecurityMessage = "An error was discovered processing the <Security> header";

		// Token: 0x040007D8 RID: 2008
		public const string InvalidSecurityTokenMessage = "An invalid security token was provided";

		// Token: 0x040007D9 RID: 2009
		public const string SecurityTokenUnavailableMessage = "Referenced security token could not be retrieved";

		// Token: 0x040007DA RID: 2010
		public const string UnsupportedAlgorithmMessage = "An unsupported signature or encryption algorithm was used";

		// Token: 0x040007DB RID: 2011
		public const string UnsupportedSecurityTokenMessage = "An unsupported token was provided";

		// Token: 0x040007DC RID: 2012
		public static readonly XmlQualifiedName FailedAuthenticationCode = new XmlQualifiedName("FailedAuthentication", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");

		// Token: 0x040007DD RID: 2013
		public static readonly XmlQualifiedName FailedCheckCode = new XmlQualifiedName("FailedCheck", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");

		// Token: 0x040007DE RID: 2014
		public static readonly XmlQualifiedName InvalidSecurityCode = new XmlQualifiedName("InvalidSecurity", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");

		// Token: 0x040007DF RID: 2015
		public static readonly XmlQualifiedName InvalidSecurityTokenCode = new XmlQualifiedName("InvalidSecurityToken", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");

		// Token: 0x040007E0 RID: 2016
		public static readonly XmlQualifiedName SecurityTokenUnavailableCode = new XmlQualifiedName("SecurityTokenUnavailable", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");

		// Token: 0x040007E1 RID: 2017
		public static readonly XmlQualifiedName UnsupportedAlgorithmCode = new XmlQualifiedName("UnsupportedAlgorithm", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");

		// Token: 0x040007E2 RID: 2018
		public static readonly XmlQualifiedName UnsupportedSecurityTokenCode = new XmlQualifiedName("UnsupportedSecurityToken", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");

		// Token: 0x040007E3 RID: 2019
		public static readonly XmlQualifiedName SecurityHeaderCode = new XmlQualifiedName("Security", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
	}
}
