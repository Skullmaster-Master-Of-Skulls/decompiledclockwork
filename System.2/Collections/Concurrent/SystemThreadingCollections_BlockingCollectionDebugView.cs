using System;
using System.Diagnostics;

namespace System.Collections.Concurrent
{
	// Token: 0x020003D0 RID: 976
	internal sealed class SystemThreadingCollections_BlockingCollectionDebugView<T>
	{
		// Token: 0x06002579 RID: 9593 RVA: 0x000AE4FC File Offset: 0x000AC6FC
		public SystemThreadingCollections_BlockingCollectionDebugView(BlockingCollection<T> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this.m_blockingCollection = collection;
		}

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x0600257A RID: 9594 RVA: 0x000AE519 File Offset: 0x000AC719
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				return this.m_blockingCollection.ToArray();
			}
		}

		// Token: 0x04002041 RID: 8257
		private BlockingCollection<T> m_blockingCollection;
	}
}
