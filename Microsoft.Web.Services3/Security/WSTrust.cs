using System;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x020001BD RID: 445
	public static class WSTrust
	{
		// Token: 0x04000855 RID: 2133
		public const string NamespaceURI = "http://schemas.xmlsoap.org/ws/2005/02/trust";

		// Token: 0x04000856 RID: 2134
		public const string Prefix = "wst";

		// Token: 0x020001BE RID: 446
		public static class AttributeNames
		{
			// Token: 0x04000857 RID: 2135
			public const string Context = "Context";

			// Token: 0x04000858 RID: 2136
			public const string Type = "Type";
		}

		// Token: 0x020001BF RID: 447
		public static class ElementNames
		{
			// Token: 0x04000859 RID: 2137
			public const string KeyType = "KeyType";

			// Token: 0x0400085A RID: 2138
			public const string KeySize = "KeySize";

			// Token: 0x0400085B RID: 2139
			public const string TokenType = "TokenType";

			// Token: 0x0400085C RID: 2140
			public const string RequestType = "RequestType";

			// Token: 0x0400085D RID: 2141
			public const string SecurityContextToken = "SecurityContextToken";

			// Token: 0x0400085E RID: 2142
			public const string RequestSecurityTokenResponse = "RequestSecurityTokenResponse";

			// Token: 0x0400085F RID: 2143
			public const string RequestSecurityToken = "RequestSecurityToken";

			// Token: 0x04000860 RID: 2144
			public const string RequestedSecurityToken = "RequestedSecurityToken";

			// Token: 0x04000861 RID: 2145
			public const string RequestedProofToken = "RequestedProofToken";

			// Token: 0x04000862 RID: 2146
			public const string RequestKeySize = "RequestKeySize";

			// Token: 0x04000863 RID: 2147
			public const string BinarySecret = "BinarySecret";

			// Token: 0x04000864 RID: 2148
			public const string Entropy = "Entropy";

			// Token: 0x04000865 RID: 2149
			public const string LifeTime = "Lifetime";

			// Token: 0x04000866 RID: 2150
			public const string ComputedKey = "ComputedKey";

			// Token: 0x04000867 RID: 2151
			public const string CancelTarget = "CancelTarget";

			// Token: 0x04000868 RID: 2152
			public const string RequestedTokenCancelled = "RequestedTokenCancelled";

			// Token: 0x04000869 RID: 2153
			public const string RequestedAttachedReference = "RequestedAttachedReference";

			// Token: 0x0400086A RID: 2154
			public const string RequestedUnattachedReference = "RequestedUnattachedReference";
		}

		// Token: 0x020001C0 RID: 448
		public static class Actions
		{
			// Token: 0x0400086B RID: 2155
			public const string RequestSecurityTokenIssue = "http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Issue";

			// Token: 0x0400086C RID: 2156
			public const string RequestSecurityTokenResponseIssue = "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Issue";

			// Token: 0x0400086D RID: 2157
			public const string RequestSecurityTokenRenew = "http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Renew";

			// Token: 0x0400086E RID: 2158
			public const string RequestSecurityTokenResponseRenew = "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Renew";

			// Token: 0x0400086F RID: 2159
			public const string RequestSecurityTokenValidate = "http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Validate";

			// Token: 0x04000870 RID: 2160
			public const string RequestSecurityTokenResponseValidate = "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Validate";

			// Token: 0x04000871 RID: 2161
			public const string RequestSecurityTokenCancel = "http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Cancel";

			// Token: 0x04000872 RID: 2162
			public const string RequestSecurityTokenResponseCancel = "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Cancel";

			// Token: 0x04000873 RID: 2163
			public const string RequestSecurityContextToken = "http://schemas.xmlsoap.org/ws/2005/02/trust/RST/SCT";

			// Token: 0x04000874 RID: 2164
			public const string RequestSecurityContextTokenResponse = "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/SCT";

			// Token: 0x04000875 RID: 2165
			public const string RequestSecurityContextTokenCancel = "http://schemas.xmlsoap.org/ws/2005/02/trust/RST/SCT/Cancel";

			// Token: 0x04000876 RID: 2166
			public const string RequestSecurityContextTokenResponseCancel = "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/SCT/Cancel";
		}

		// Token: 0x020001C1 RID: 449
		public static class RequestTypes
		{
			// Token: 0x04000877 RID: 2167
			public const string Issue = "http://schemas.xmlsoap.org/ws/2005/02/trust/Issue";

			// Token: 0x04000878 RID: 2168
			public const string Renew = "http://schemas.xmlsoap.org/ws/2005/02/trust/Renew";

			// Token: 0x04000879 RID: 2169
			public const string Validate = "http://schemas.xmlsoap.org/ws/2005/02/trust/Validate";

			// Token: 0x0400087A RID: 2170
			public const string Cancel = "http://schemas.xmlsoap.org/ws/2005/02/trust/Cancel";
		}

		// Token: 0x020001C2 RID: 450
		public static class TokenTypes
		{
			// Token: 0x0400087B RID: 2171
			public const string SecurityContextToken = "http://schemas.xmlsoap.org/ws/2005/02/sc/sct";

			// Token: 0x0400087C RID: 2172
			public const string SAMLAssertion = "urn:oasis:names:tc:SAML:1.0:assertion#Assertion";

			// Token: 0x0400087D RID: 2173
			public const string XrMLLicense = "urn:mpeg:mpeg21:2003:01-REL-R-NS#license";

			// Token: 0x0400087E RID: 2174
			public const string UsernameToken = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#UsernameToken";

			// Token: 0x0400087F RID: 2175
			public const string EncryptedKeyToken = "http://docs.oasis-open.org/wss/oasis-wss-soap-message-security-1.1#EncryptedKey";

			// Token: 0x04000880 RID: 2176
			public const string GSSKerberosv5APREQ = "http://docs.oasis-open.org/wss/oasis-wss-kerberos-token-profile-1.1#GSS_Kerberosv5_AP_REQ";

			// Token: 0x04000881 RID: 2177
			public const string X509v3 = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509v3";

			// Token: 0x04000882 RID: 2178
			public const string DerivedKeyToken = "http://schemas.xmlsoap.org/ws/2005/02/sc/dk";
		}

		// Token: 0x020001C3 RID: 451
		public static class ComputedKeyAlgorithms
		{
			// Token: 0x04000883 RID: 2179
			public const string PSHA1 = "http://schemas.xmlsoap.org/ws/2005/02/trust/CK/PSHA1";
		}
	}
}
