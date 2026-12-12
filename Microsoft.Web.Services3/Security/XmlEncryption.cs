using System;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x020001C4 RID: 452
	public static class XmlEncryption
	{
		// Token: 0x04000884 RID: 2180
		public const string NamespaceURI = "http://www.w3.org/2001/04/xmlenc#";

		// Token: 0x04000885 RID: 2181
		public const string Prefix = "xenc";

		// Token: 0x020001C5 RID: 453
		public static class AlgorithmURI
		{
			// Token: 0x04000886 RID: 2182
			public const string DES = "http://www.w3.org/2001/04/xmlenc#des-cbc";

			// Token: 0x04000887 RID: 2183
			public const string TripleDES = "http://www.w3.org/2001/04/xmlenc#tripledes-cbc";

			// Token: 0x04000888 RID: 2184
			public const string AES128 = "http://www.w3.org/2001/04/xmlenc#aes128-cbc";

			// Token: 0x04000889 RID: 2185
			public const string AES256 = "http://www.w3.org/2001/04/xmlenc#aes256-cbc";

			// Token: 0x0400088A RID: 2186
			public const string AES192 = "http://www.w3.org/2001/04/xmlenc#aes192-cbc";

			// Token: 0x0400088B RID: 2187
			public const string RSA15 = "http://www.w3.org/2001/04/xmlenc#rsa-1_5";

			// Token: 0x0400088C RID: 2188
			public const string RSAOAEP = "http://www.w3.org/2001/04/xmlenc#rsa-oaep-mgf1p";

			// Token: 0x0400088D RID: 2189
			public const string TripleDESKeyWrap = "http://www.w3.org/2001/04/xmlenc#kw-tripledes";

			// Token: 0x0400088E RID: 2190
			public const string AES128KeyWrap = "http://www.w3.org/2001/04/xmlenc#kw-aes128";

			// Token: 0x0400088F RID: 2191
			public const string AES256KeyWrap = "http://www.w3.org/2001/04/xmlenc#kw-aes256";

			// Token: 0x04000890 RID: 2192
			public const string AES192KeyWrap = "http://www.w3.org/2001/04/xmlenc#kw-aes192";

			// Token: 0x04000891 RID: 2193
			public const string SHA1 = "http://www.w3.org/2000/09/xmldsig#sha1";

			// Token: 0x04000892 RID: 2194
			public const string SHA256 = "http://www.w3.org/2001/04/xmlenc#sha256";

			// Token: 0x04000893 RID: 2195
			public const string SHA512 = "http://www.w3.org/2001/04/xmlenc#sha512";
		}

		// Token: 0x020001C6 RID: 454
		public static class AttributeNames
		{
			// Token: 0x04000894 RID: 2196
			public const string Algorithm = "Algorithm";

			// Token: 0x04000895 RID: 2197
			public const string Id = "Id";

			// Token: 0x04000896 RID: 2198
			public const string Type = "Type";

			// Token: 0x04000897 RID: 2199
			public const string URI = "URI";
		}

		// Token: 0x020001C7 RID: 455
		public static class ElementNames
		{
			// Token: 0x04000898 RID: 2200
			public const string CipherData = "CipherData";

			// Token: 0x04000899 RID: 2201
			public const string CipherValue = "CipherValue";

			// Token: 0x0400089A RID: 2202
			public const string DataReference = "DataReference";

			// Token: 0x0400089B RID: 2203
			public const string EncryptedKey = "EncryptedKey";

			// Token: 0x0400089C RID: 2204
			public const string EncryptedData = "EncryptedData";

			// Token: 0x0400089D RID: 2205
			public const string EncryptionMethod = "EncryptionMethod";

			// Token: 0x0400089E RID: 2206
			public const string ReferenceList = "ReferenceList";

			// Token: 0x0400089F RID: 2207
			public const string CarriedKeyName = "CarriedKeyName";
		}

		// Token: 0x020001C8 RID: 456
		public static class TypeURI
		{
			// Token: 0x040008A0 RID: 2208
			public const string Element = "http://www.w3.org/2001/04/xmlenc#Element";

			// Token: 0x040008A1 RID: 2209
			public const string Content = "http://www.w3.org/2001/04/xmlenc#Content";

			// Token: 0x040008A2 RID: 2210
			public const string EncryptedKey = "http://www.w3.org/2001/04/xmlenc#EncryptedKey";
		}
	}
}
