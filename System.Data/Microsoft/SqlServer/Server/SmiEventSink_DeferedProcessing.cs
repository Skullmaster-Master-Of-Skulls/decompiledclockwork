using System;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x02000038 RID: 56
	internal class SmiEventSink_DeferedProcessing : SmiEventSink_Default
	{
		// Token: 0x06000200 RID: 512 RVA: 0x001DD308 File Offset: 0x001DC708
		internal SmiEventSink_DeferedProcessing(SmiEventSink parent)
			: base(parent)
		{
		}

		// Token: 0x06000201 RID: 513 RVA: 0x001DD328 File Offset: 0x001DC728
		protected override void DispatchMessages(bool ignoreNonFatalMessages)
		{
		}
	}
}
