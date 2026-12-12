using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x020003BE RID: 958
	internal sealed class System_DictionaryDebugView<K, V>
	{
		// Token: 0x06002405 RID: 9221 RVA: 0x000A8F48 File Offset: 0x000A7148
		public System_DictionaryDebugView(IDictionary<K, V> dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			this.dict = dictionary;
		}

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x06002406 RID: 9222 RVA: 0x000A8F68 File Offset: 0x000A7168
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public KeyValuePair<K, V>[] Items
		{
			get
			{
				KeyValuePair<K, V>[] array = new KeyValuePair<K, V>[this.dict.Count];
				this.dict.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x04001FE6 RID: 8166
		private IDictionary<K, V> dict;
	}
}
