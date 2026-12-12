using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x020003BB RID: 955
	internal sealed class System_CollectionDebugView<T>
	{
		// Token: 0x060023FF RID: 9215 RVA: 0x000A8EAA File Offset: 0x000A70AA
		public System_CollectionDebugView(ICollection<T> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this.collection = collection;
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06002400 RID: 9216 RVA: 0x000A8EC8 File Offset: 0x000A70C8
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				T[] array = new T[this.collection.Count];
				this.collection.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x04001FE3 RID: 8163
		private ICollection<T> collection;
	}
}
