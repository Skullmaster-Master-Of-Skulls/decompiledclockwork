using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x020003CC RID: 972
	internal class SortedSetDebugView<T>
	{
		// Token: 0x0600252B RID: 9515 RVA: 0x000AD518 File Offset: 0x000AB718
		public SortedSetDebugView(SortedSet<T> set)
		{
			if (set == null)
			{
				throw new ArgumentNullException("set");
			}
			this.set = set;
		}

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x0600252C RID: 9516 RVA: 0x000AD535 File Offset: 0x000AB735
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				return this.set.ToArray();
			}
		}

		// Token: 0x04002030 RID: 8240
		private SortedSet<T> set;
	}
}
