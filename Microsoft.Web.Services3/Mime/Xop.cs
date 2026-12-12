using System;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000F1 RID: 241
	public static class Xop
	{
		// Token: 0x040005F2 RID: 1522
		public const string Prefix = "xop";

		// Token: 0x040005F3 RID: 1523
		public const string NamespaceURI = "http://www.w3.org/2004/08/xop/include";

		// Token: 0x040005F4 RID: 1524
		public const string ContentTypeBase = "application/xop+xml";

		// Token: 0x040005F5 RID: 1525
		public const string CidScheme = "cid";

		// Token: 0x020000F2 RID: 242
		public static class ContentTypeParameterNames
		{
			// Token: 0x040005F6 RID: 1526
			public const string Boundary = "boundary";

			// Token: 0x040005F7 RID: 1527
			public const string CharSet = "charset";

			// Token: 0x040005F8 RID: 1528
			public const string Start = "start";

			// Token: 0x040005F9 RID: 1529
			public const string StartInfo = "start-info";

			// Token: 0x040005FA RID: 1530
			public const string Type = "type";
		}

		// Token: 0x020000F3 RID: 243
		public static class AttributeNames
		{
			// Token: 0x040005FB RID: 1531
			public const string Href = "href";
		}

		// Token: 0x020000F4 RID: 244
		public static class ElementNames
		{
			// Token: 0x040005FC RID: 1532
			public const string Include = "Include";
		}
	}
}
