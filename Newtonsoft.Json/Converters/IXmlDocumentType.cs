using System;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000E7 RID: 231
	internal interface IXmlDocumentType : IXmlNode
	{
		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000C77 RID: 3191
		string Name { get; }

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000C78 RID: 3192
		string System { get; }

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000C79 RID: 3193
		string Public { get; }

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000C7A RID: 3194
		string InternalSubset { get; }
	}
}
