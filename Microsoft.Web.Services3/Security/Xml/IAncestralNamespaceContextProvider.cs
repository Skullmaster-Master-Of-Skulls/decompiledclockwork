using System;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x02000274 RID: 628
	internal interface IAncestralNamespaceContextProvider
	{
		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x0600121E RID: 4638
		string CurrentNodeName { get; }

		// Token: 0x0600121F RID: 4639
		string LookupNamespace(string prefix);
	}
}
