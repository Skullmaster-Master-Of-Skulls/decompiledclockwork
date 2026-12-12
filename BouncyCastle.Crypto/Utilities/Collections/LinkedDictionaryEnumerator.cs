using System;
using System.Collections;

namespace Org.BouncyCastle.Utilities.Collections
{
	// Token: 0x0200061D RID: 1565
	internal class LinkedDictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		// Token: 0x0600314D RID: 12621 RVA: 0x0010B750 File Offset: 0x0010A750
		internal LinkedDictionaryEnumerator(LinkedDictionary parent)
		{
			this.parent = parent;
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x0600314E RID: 12622 RVA: 0x0010B774 File Offset: 0x0010A774
		public virtual object Current
		{
			get
			{
				return this.Entry;
			}
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x0600314F RID: 12623 RVA: 0x0010B78C File Offset: 0x0010A78C
		public virtual DictionaryEntry Entry
		{
			get
			{
				object currentKey = this.CurrentKey;
				return new DictionaryEntry(currentKey, this.parent.hash[currentKey]);
			}
		}

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06003150 RID: 12624 RVA: 0x0010B7B8 File Offset: 0x0010A7B8
		public virtual object Key
		{
			get
			{
				return this.CurrentKey;
			}
		}

		// Token: 0x06003151 RID: 12625 RVA: 0x0010B7CC File Offset: 0x0010A7CC
		public virtual bool MoveNext()
		{
			return this.pos < this.parent.keys.Count && ++this.pos < this.parent.keys.Count;
		}

		// Token: 0x06003152 RID: 12626 RVA: 0x0010B818 File Offset: 0x0010A818
		public virtual void Reset()
		{
			this.pos = -1;
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06003153 RID: 12627 RVA: 0x0010B82C File Offset: 0x0010A82C
		public virtual object Value
		{
			get
			{
				return this.parent.hash[this.CurrentKey];
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06003154 RID: 12628 RVA: 0x0010B850 File Offset: 0x0010A850
		private object CurrentKey
		{
			get
			{
				if (this.pos < 0 || this.pos >= this.parent.keys.Count)
				{
					throw new InvalidOperationException();
				}
				return this.parent.keys[this.pos];
			}
		}

		// Token: 0x04001832 RID: 6194
		private readonly LinkedDictionary parent;

		// Token: 0x04001833 RID: 6195
		private int pos = -1;
	}
}
