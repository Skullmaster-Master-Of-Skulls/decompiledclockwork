using System;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x020001B5 RID: 437
	public static class WSSecurity
	{
		// Token: 0x04000839 RID: 2105
		public const string NamespaceURI = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd";

		// Token: 0x0400083A RID: 2106
		public const string Prefix = "wsse";

		// Token: 0x0400083B RID: 2107
		public const string SpecLocation = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0";

		// Token: 0x020001B6 RID: 438
		public static class AttributeNames
		{
			// Token: 0x0400083C RID: 2108
			public const string EncodingType = "EncodingType";

			// Token: 0x0400083D RID: 2109
			public const string IdentifierType = "IdentifierType";

			// Token: 0x0400083E RID: 2110
			public const string Type = "Type";

			// Token: 0x0400083F RID: 2111
			public const string Uri = "URI";

			// Token: 0x04000840 RID: 2112
			public const string ValueType = "ValueType";
		}

		// Token: 0x020001B7 RID: 439
		public static class ElementNames
		{
			// Token: 0x04000841 RID: 2113
			public const string BinarySecurityToken = "BinarySecurityToken";

			// Token: 0x04000842 RID: 2114
			public const string KeyIdentifier = "KeyIdentifier";

			// Token: 0x04000843 RID: 2115
			public const string Nonce = "Nonce";

			// Token: 0x04000844 RID: 2116
			public const string Reference = "Reference";

			// Token: 0x04000845 RID: 2117
			public const string Security = "Security";

			// Token: 0x04000846 RID: 2118
			public const string SecurityTokenReference = "SecurityTokenReference";

			// Token: 0x04000847 RID: 2119
			public const string Username = "Username";

			// Token: 0x04000848 RID: 2120
			public const string Password = "Password";

			// Token: 0x04000849 RID: 2121
			public const string UsernameToken = "UsernameToken";

			// Token: 0x0400084A RID: 2122
			public const string Embedded = "Embedded";

			// Token: 0x0400084B RID: 2123
			public const string TransformationParameters = "TransformationParameters";
		}

		// Token: 0x020001B8 RID: 440
		public static class EncodingTypes
		{
			// Token: 0x0400084C RID: 2124
			public const string Base64Encoding = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary";
		}

		// Token: 0x020001B9 RID: 441
		public static class ValueTypes
		{
			// Token: 0x0400084D RID: 2125
			public const string GSSKerberosv5APREQ = "http://docs.oasis-open.org/wss/oasis-wss-kerberos-token-profile-1.1#GSS_Kerberosv5_AP_REQ";

			// Token: 0x0400084E RID: 2126
			public const string GSSKerberosv5APREQ1510 = "http://docs.oasis-open.org/wss/oasis-wss-kerberos-token-profile-1.1#GSS_Kerberosv5_AP_REQ1510";

			// Token: 0x0400084F RID: 2127
			public const string X509v3 = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509v3";
		}
	}
}
