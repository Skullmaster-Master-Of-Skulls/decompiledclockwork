using System;
using System.Collections.Generic;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000E9 RID: 233
	internal interface IXmlNode
	{
		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000C7E RID: 3198
		XmlNodeType NodeType { get; }

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000C7F RID: 3199
		string LocalName { get; }

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000C80 RID: 3200
		List<IXmlNode> ChildNodes { get; }

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000C81 RID: 3201
		List<IXmlNode> Attributes { get; }

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000C82 RID: 3202
		IXmlNode ParentNode { get; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000C83 RID: 3203
		// (set) Token: 0x06000C84 RID: 3204
		string Value { get; set; }

		// Token: 0x06000C85 RID: 3205
		IXmlNode AppendChild(IXmlNode newChild);

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000C86 RID: 3206
		string NamespaceUri { get; }

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000C87 RID: 3207
		object WrappedNode { get; }
	}
}
