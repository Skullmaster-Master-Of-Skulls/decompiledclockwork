using System;
using System.Threading;

namespace Microsoft
{
	/// <summary>Holds static values for <see cref="T:Microsoft.Progress`1" />.</summary>
	/// <remarks>This avoids one static instance per type T.</remarks>
	// Token: 0x02000006 RID: 6
	internal static class ProgressStatics
	{
		/// <summary>A default synchronization context that targets the ThreadPool.</summary>
		// Token: 0x04000005 RID: 5
		internal static readonly SynchronizationContext DefaultContext = new SynchronizationContext();
	}
}
