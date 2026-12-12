using System;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x020001B2 RID: 434
	public static class WSSecureConversation
	{
		// Token: 0x0400082A RID: 2090
		public const string NamespaceURI = "http://schemas.xmlsoap.org/ws/2005/02/sc";

		// Token: 0x0400082B RID: 2091
		public const string Prefix = "wssc";

		// Token: 0x0400082C RID: 2092
		public const string DefaultLabel = "WS-SecureConversationWS-SecureConversation";

		// Token: 0x020001B3 RID: 435
		public static class ElementNames
		{
			// Token: 0x0400082D RID: 2093
			public const string Keys = "Keys";

			// Token: 0x0400082E RID: 2094
			public const string SecurityContextToken = "SecurityContextToken";

			// Token: 0x0400082F RID: 2095
			public const string DerivedKeyToken = "DerivedKeyToken";

			// Token: 0x04000830 RID: 2096
			public const string Properties = "Properties";

			// Token: 0x04000831 RID: 2097
			public const string Generation = "Generation";

			// Token: 0x04000832 RID: 2098
			public const string Offset = "Offset";

			// Token: 0x04000833 RID: 2099
			public const string Length = "Length";

			// Token: 0x04000834 RID: 2100
			public const string Label = "Label";

			// Token: 0x04000835 RID: 2101
			public const string Nonce = "Nonce";

			// Token: 0x04000836 RID: 2102
			public const string Name = "Name";

			// Token: 0x04000837 RID: 2103
			public const string Identifier = "Identifier";
		}

		// Token: 0x020001B4 RID: 436
		public static class KeyGenerationAlgorithms
		{
			// Token: 0x04000838 RID: 2104
			public const string PSHA1 = "http://schemas.xmlsoap.org/ws/2005/02/sc/dk/p_sha1";
		}
	}
}
