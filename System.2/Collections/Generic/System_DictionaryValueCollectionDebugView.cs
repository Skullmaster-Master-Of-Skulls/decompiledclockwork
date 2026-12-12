using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x020003C0 RID: 960
	internal sealed class System_DictionaryValueCollectionDebugView<TKey, TValue>
	{
		// Token: 0x06002409 RID: 9225 RVA: 0x000A8FD8 File Offset: 0x000A71D8
		public System_DictionaryValueCollectionDebugView(ICollection<TValue> collection)
		{
			if (collection == null)
			{
				global::System.ThrowHelper.ThrowArgumentNullException(global::System.ExceptionArgument.collection);
			}
			this.collection = collection;
		}

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x0600240A RID: 9226 RVA: 0x000A8FF0 File Offset: 0x000A71F0
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public TValue[] Items
		{
			get
			{
				TValue[] array = new TValue[this.collection.Count];
				this.collection.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x04001FE8 RID: 8168
		private ICollection<TValue> collection;
	}
}
