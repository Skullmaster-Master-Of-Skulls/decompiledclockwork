using System;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x020001C9 RID: 457
	public static class XmlSignature
	{
		// Token: 0x040008A3 RID: 2211
		public const string NamespaceURI = "http://www.w3.org/2000/09/xmldsig#";

		// Token: 0x040008A4 RID: 2212
		public const string Prefix = "ds";

		// Token: 0x020001CA RID: 458
		public static class AlgorithmURI
		{
			// Token: 0x040008A5 RID: 2213
			public const string DSASHA1 = "http://www.w3.org/2000/09/xmldsig#dsa-sha1";

			// Token: 0x040008A6 RID: 2214
			public const string HMACSHA1 = "http://www.w3.org/2000/09/xmldsig#hmac-sha1";

			// Token: 0x040008A7 RID: 2215
			public const string RSASHA1 = "http://www.w3.org/2000/09/xmldsig#rsa-sha1";

			// Token: 0x040008A8 RID: 2216
			public const string SHA1 = "http://www.w3.org/2000/09/xmldsig#sha1";

			// Token: 0x040008A9 RID: 2217
			public const string Base64Transform = "http://www.w3.org/2000/09/xmldsig#base64";

			// Token: 0x040008AA RID: 2218
			public const string EnvelopedSignatureTransform = "http://www.w3.org/2000/09/xmldsig#enveloped-signature";

			// Token: 0x040008AB RID: 2219
			public const string ExclusiveC14NTransform = "http://www.w3.org/2001/10/xml-exc-c14n#";

			// Token: 0x040008AC RID: 2220
			public const string ExclusiveC14NWithCommentsTransform = "http://www.w3.org/2001/10/xml-exc-c14n#WithComments";

			// Token: 0x040008AD RID: 2221
			public const string InclusiveC14NTransform = "http://www.w3.org/TR/2001/REC-xml-c14n-20010315";

			// Token: 0x040008AE RID: 2222
			public const string InclusiveC14NWithCommentsTransform = "http://www.w3.org/TR/2001/REC-xml-c14n-20010315#WithComments";

			// Token: 0x040008AF RID: 2223
			public const string XPathTransform = "http://www.w3.org/TR/1999/REC-xpath-19991116";

			// Token: 0x040008B0 RID: 2224
			public const string XsltTransform = "http://www.w3.org/TR/1999/REC-xslt-19991116";
		}

		// Token: 0x020001CB RID: 459
		public static class AttributeNames
		{
			// Token: 0x040008B1 RID: 2225
			public const string Algorithm = "Algorithm";
		}

		// Token: 0x020001CC RID: 460
		public static class ElementNames
		{
			// Token: 0x040008B2 RID: 2226
			public const string KeyInfo = "KeyInfo";

			// Token: 0x040008B3 RID: 2227
			public const string KeyName = "KeyName";

			// Token: 0x040008B4 RID: 2228
			public const string Signature = "Signature";

			// Token: 0x040008B5 RID: 2229
			public const string SignatureMethod = "SignatureMethod";

			// Token: 0x040008B6 RID: 2230
			public const string SignedInfo = "SignedInfo";

			// Token: 0x040008B7 RID: 2231
			public const string Reference = "Reference";

			// Token: 0x040008B8 RID: 2232
			public const string Transform = "Transform";

			// Token: 0x040008B9 RID: 2233
			public const string CanonicalizationMethod = "CanonicalizationMethod";

			// Token: 0x040008BA RID: 2234
			public const string SignatureValue = "SignatureValue";

			// Token: 0x040008BB RID: 2235
			public const string Object = "Object";
		}
	}
}
