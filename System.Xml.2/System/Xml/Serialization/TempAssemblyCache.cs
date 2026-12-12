using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x0200013E RID: 318
	internal class TempAssemblyCache
	{
		// Token: 0x170004AB RID: 1195
		internal TempAssembly this[string ns, object o]
		{
			get
			{
				return (TempAssembly)this.cache[new TempAssemblyCacheKey(ns, o)];
			}
		}

		// Token: 0x060016EB RID: 5867 RVA: 0x00065B64 File Offset: 0x00063D64
		internal void Add(string ns, object o, TempAssembly assembly)
		{
			TempAssemblyCacheKey tempAssemblyCacheKey = new TempAssemblyCacheKey(ns, o);
			lock (this)
			{
				if (this.cache[tempAssemblyCacheKey] != assembly)
				{
					Hashtable hashtable = new Hashtable();
					foreach (object obj in this.cache.Keys)
					{
						hashtable.Add(obj, this.cache[obj]);
					}
					this.cache = hashtable;
					this.cache[tempAssemblyCacheKey] = assembly;
				}
			}
		}

		// Token: 0x04000AAC RID: 2732
		private Hashtable cache = new Hashtable();
	}
}
