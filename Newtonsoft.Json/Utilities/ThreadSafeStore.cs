using System;
using System.Collections.Generic;
using System.Threading;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000063 RID: 99
	internal class ThreadSafeStore<TKey, TValue>
	{
		// Token: 0x060005C0 RID: 1472 RVA: 0x00018EB5 File Offset: 0x000170B5
		public ThreadSafeStore(Func<TKey, TValue> creator)
		{
			if (creator == null)
			{
				throw new ArgumentNullException("creator");
			}
			this._creator = creator;
			this._store = new Dictionary<TKey, TValue>();
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00018EE8 File Offset: 0x000170E8
		public TValue Get(TKey key)
		{
			TValue tvalue;
			if (!this._store.TryGetValue(key, out tvalue))
			{
				return this.AddValue(key);
			}
			return tvalue;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00018F10 File Offset: 0x00017110
		private TValue AddValue(TKey key)
		{
			TValue tvalue = this._creator(key);
			object @lock = this._lock;
			TValue tvalue3;
			lock (@lock)
			{
				if (this._store == null)
				{
					this._store = new Dictionary<TKey, TValue>();
					this._store[key] = tvalue;
				}
				else
				{
					TValue tvalue2;
					if (this._store.TryGetValue(key, out tvalue2))
					{
						return tvalue2;
					}
					Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>(this._store);
					dictionary[key] = tvalue;
					Thread.MemoryBarrier();
					this._store = dictionary;
				}
				tvalue3 = tvalue;
			}
			return tvalue3;
		}

		// Token: 0x040001FD RID: 509
		private readonly object _lock = new object();

		// Token: 0x040001FE RID: 510
		private Dictionary<TKey, TValue> _store;

		// Token: 0x040001FF RID: 511
		private readonly Func<TKey, TValue> _creator;
	}
}
