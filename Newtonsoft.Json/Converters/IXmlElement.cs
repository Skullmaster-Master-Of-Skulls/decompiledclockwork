using System;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000E8 RID: 232
	internal interface IXmlElement : IXmlNode
	{
		// Token: 0x06000C7B RID: 3195
		void SetAttributeNode(IXmlNode attribute);

		// Token: 0x06000C7C RID: 3196
		string GetPrefixOfNamespace(string namespaceUri);

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000C7D RID: 3197
		bool IsEmpty { get; }
	}
}
