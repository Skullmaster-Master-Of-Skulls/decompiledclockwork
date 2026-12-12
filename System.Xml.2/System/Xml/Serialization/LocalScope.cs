using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace System.Xml.Serialization
{
	// Token: 0x02000135 RID: 309
	internal class LocalScope
	{
		// Token: 0x0600169F RID: 5791 RVA: 0x00063E09 File Offset: 0x00062009
		public LocalScope()
		{
			this.locals = new Dictionary<string, LocalBuilder>();
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x00063E1C File Offset: 0x0006201C
		public LocalScope(LocalScope parent)
			: this()
		{
			this.parent = parent;
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x00063E2B File Offset: 0x0006202B
		public void Add(string key, LocalBuilder value)
		{
			this.locals.Add(key, value);
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x00063E3A File Offset: 0x0006203A
		public bool ContainsKey(string key)
		{
			return this.locals.ContainsKey(key) || (this.parent != null && this.parent.ContainsKey(key));
		}

		// Token: 0x060016A3 RID: 5795 RVA: 0x00063E62 File Offset: 0x00062062
		public bool TryGetValue(string key, out LocalBuilder value)
		{
			if (this.locals.TryGetValue(key, out value))
			{
				return true;
			}
			if (this.parent != null)
			{
				return this.parent.TryGetValue(key, out value);
			}
			value = null;
			return false;
		}

		// Token: 0x170004A3 RID: 1187
		public LocalBuilder this[string key]
		{
			get
			{
				LocalBuilder localBuilder;
				this.TryGetValue(key, out localBuilder);
				return localBuilder;
			}
			set
			{
				this.locals[key] = value;
			}
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x00063EB8 File Offset: 0x000620B8
		public void AddToFreeLocals(Dictionary<Tuple<Type, string>, Queue<LocalBuilder>> freeLocals)
		{
			foreach (KeyValuePair<string, LocalBuilder> keyValuePair in this.locals)
			{
				Tuple<Type, string> tuple = new Tuple<Type, string>(keyValuePair.Value.LocalType, keyValuePair.Key);
				Queue<LocalBuilder> queue;
				if (freeLocals.TryGetValue(tuple, out queue))
				{
					queue.Enqueue(keyValuePair.Value);
				}
				else
				{
					queue = new Queue<LocalBuilder>();
					queue.Enqueue(keyValuePair.Value);
					freeLocals.Add(tuple, queue);
				}
			}
		}

		// Token: 0x04000A90 RID: 2704
		public readonly LocalScope parent;

		// Token: 0x04000A91 RID: 2705
		private readonly Dictionary<string, LocalBuilder> locals;
	}
}
