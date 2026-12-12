using System;
using System.Web.Services.Description;
using System.Xml.Serialization;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000FC RID: 252
	internal class SoapClientMethod
	{
		// Token: 0x0400054B RID: 1355
		internal XmlSerializer returnSerializer;

		// Token: 0x0400054C RID: 1356
		internal XmlSerializer parameterSerializer;

		// Token: 0x0400054D RID: 1357
		internal XmlSerializer inHeaderSerializer;

		// Token: 0x0400054E RID: 1358
		internal XmlSerializer outHeaderSerializer;

		// Token: 0x0400054F RID: 1359
		internal string action;

		// Token: 0x04000550 RID: 1360
		internal LogicalMethodInfo methodInfo;

		// Token: 0x04000551 RID: 1361
		internal SoapHeaderMapping[] inHeaderMappings;

		// Token: 0x04000552 RID: 1362
		internal SoapHeaderMapping[] outHeaderMappings;

		// Token: 0x04000553 RID: 1363
		internal SoapReflectedExtension[] extensions;

		// Token: 0x04000554 RID: 1364
		internal object[] extensionInitializers;

		// Token: 0x04000555 RID: 1365
		internal bool oneWay;

		// Token: 0x04000556 RID: 1366
		internal bool rpc;

		// Token: 0x04000557 RID: 1367
		internal SoapBindingUse use;

		// Token: 0x04000558 RID: 1368
		internal SoapParameterStyle paramStyle;
	}
}
