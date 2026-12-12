using System;

namespace Microsoft.Data.Edm.Internal
{
	/// <summary>
	/// Interface describing anything that can have cached data that might need flushing.
	/// </summary>
	// Token: 0x020001C6 RID: 454
	internal interface IFlushCaches
	{
		// Token: 0x06000AC1 RID: 2753
		void FlushCaches();
	}
}
