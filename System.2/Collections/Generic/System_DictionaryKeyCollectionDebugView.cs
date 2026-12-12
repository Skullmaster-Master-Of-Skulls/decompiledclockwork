using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x020003BF RID: 959
	internal sealed class System_DictionaryKeyCollectionDebugView<TKey, TValue>
	{
		// Token: 0x06002407 RID: 9223 RVA: 0x000A8F94 File Offset: 0x000A7194
		public System_DictionaryKeyCollectionDebugView(ICollection<TKey> collection)
		{
			if (collection == null)
			{
				global::System.ThrowHelper.ThrowArgumentNullException(global::System.ExceptionArgument.collection);
			}
			this.collection = collection;
		}

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x06002408 RID: 9224 RVA: 0x000A8FAC File Offset: 0x000A71AC
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public TKey[] Items
		{
			get
			{
				TKey[] array = new TKey[this.collection.Count];
				this.collection.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x04001FE7 RID: 8167
		private ICollection<TKey> collection;
	}
}
