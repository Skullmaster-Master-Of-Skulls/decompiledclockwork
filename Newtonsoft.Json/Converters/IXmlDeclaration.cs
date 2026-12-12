using System;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000E6 RID: 230
	internal interface IXmlDeclaration : IXmlNode
	{
		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000C72 RID: 3186
		string Version { get; }

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000C73 RID: 3187
		// (set) Token: 0x06000C74 RID: 3188
		string Encoding { get; set; }

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000C75 RID: 3189
		// (set) Token: 0x06000C76 RID: 3190
		string Standalone { get; set; }
	}
}
