using System;
using System.Collections.Specialized;

namespace System.Web.Configuration
{
	// Token: 0x020006AA RID: 1706
	internal class BrowserTree : OrderedDictionary
	{
		// Token: 0x060052BF RID: 21183 RVA: 0x001235C4 File Offset: 0x001217C4
		internal BrowserTree()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}
	}
}
