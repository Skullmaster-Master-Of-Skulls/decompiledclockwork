using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003E7 RID: 999
	[Guid("4cf68d33-e3f2-4964-b85e-945b4f7e2f21")]
	[ComImport]
	internal interface INotifyCollectionChangedEventArgs
	{
		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06002607 RID: 9735
		NotifyCollectionChangedAction Action { get; }

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06002608 RID: 9736
		IList NewItems { get; }

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06002609 RID: 9737
		IList OldItems { get; }

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x0600260A RID: 9738
		int NewStartingIndex { get; }

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x0600260B RID: 9739
		int OldStartingIndex { get; }
	}
}
