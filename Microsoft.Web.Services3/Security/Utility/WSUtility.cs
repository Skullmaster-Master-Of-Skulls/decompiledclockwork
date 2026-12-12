using System;

namespace Microsoft.Web.Services3.Security.Utility
{
	// Token: 0x02000266 RID: 614
	public static class WSUtility
	{
		// Token: 0x04000AB2 RID: 2738
		public const string NamespaceURI = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd";

		// Token: 0x04000AB3 RID: 2739
		public const string Prefix = "wsu";

		// Token: 0x04000AB4 RID: 2740
		public const string TimeFormat = "yyyy-MM-ddTHH:mm:ssZ";

		// Token: 0x02000267 RID: 615
		public static class AttributeNames
		{
			// Token: 0x04000AB5 RID: 2741
			public const string Id = "Id";

			// Token: 0x04000AB6 RID: 2742
			public const string ValueType = "ValueType";
		}

		// Token: 0x02000268 RID: 616
		public static class ElementNames
		{
			// Token: 0x04000AB7 RID: 2743
			public const string Timestamp = "Timestamp";

			// Token: 0x04000AB8 RID: 2744
			public const string Created = "Created";

			// Token: 0x04000AB9 RID: 2745
			public const string Expires = "Expires";
		}
	}
}
