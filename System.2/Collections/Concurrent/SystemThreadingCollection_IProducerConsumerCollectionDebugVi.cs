using System;
using System.Diagnostics;

namespace System.Collections.Concurrent
{
	// Token: 0x020003D2 RID: 978
	internal sealed class SystemThreadingCollection_IProducerConsumerCollectionDebugView<T>
	{
		// Token: 0x0600259C RID: 9628 RVA: 0x000AEE24 File Offset: 0x000AD024
		public SystemThreadingCollection_IProducerConsumerCollectionDebugView(IProducerConsumerCollection<T> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this.m_collection = collection;
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x0600259D RID: 9629 RVA: 0x000AEE41 File Offset: 0x000AD041
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				return this.m_collection.ToArray();
			}
		}

		// Token: 0x04002047 RID: 8263
		private IProducerConsumerCollection<T> m_collection;
	}
}
