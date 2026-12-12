using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x020003BC RID: 956
	internal sealed class System_QueueDebugView<T>
	{
		// Token: 0x06002401 RID: 9217 RVA: 0x000A8EF4 File Offset: 0x000A70F4
		public System_QueueDebugView(Queue<T> queue)
		{
			if (queue == null)
			{
				throw new ArgumentNullException("queue");
			}
			this.queue = queue;
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06002402 RID: 9218 RVA: 0x000A8F11 File Offset: 0x000A7111
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				return this.queue.ToArray();
			}
		}

		// Token: 0x04001FE4 RID: 8164
		private Queue<T> queue;
	}
}
