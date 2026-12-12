using System;
using System.Collections;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000C5 RID: 197
	internal class ClientTypeCache
	{
		// Token: 0x170001CC RID: 460
		internal object this[Type key]
		{
			get
			{
				return this.cache[key];
			}
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x000366F4 File Offset: 0x000348F4
		internal void Add(Type key, object value)
		{
			lock (this)
			{
				if (this.cache[key] != value)
				{
					Hashtable hashtable = new Hashtable();
					foreach (object obj in this.cache.Keys)
					{
						hashtable.Add(obj, this.cache[obj]);
					}
					this.cache = hashtable;
					this.cache[key] = value;
				}
			}
		}

		// Token: 0x040004AF RID: 1199
		private Hashtable cache = new Hashtable();
	}
}
