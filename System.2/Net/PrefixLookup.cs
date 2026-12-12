using System;
using System.Collections.Generic;

namespace System.Net
{
	// Token: 0x020001DD RID: 477
	internal class PrefixLookup
	{
		// Token: 0x060012A9 RID: 4777 RVA: 0x000631FE File Offset: 0x000613FE
		public PrefixLookup()
			: this(100)
		{
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x00063208 File Offset: 0x00061408
		public PrefixLookup(int capacity)
		{
			this.capacity = capacity;
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x00063224 File Offset: 0x00061424
		public void Add(string prefix, object value)
		{
			if (this.capacity == 0 || prefix == null || prefix.Length == 0 || value == null)
			{
				return;
			}
			LinkedList<PrefixLookup.PrefixValuePair> linkedList = this.lruList;
			lock (linkedList)
			{
				if (this.lruList.First != null && this.lruList.First.Value.prefix.Equals(prefix))
				{
					this.lruList.First.Value.value = value;
				}
				else
				{
					this.lruList.AddFirst(new PrefixLookup.PrefixValuePair(prefix, value));
					while (this.lruList.Count > this.capacity)
					{
						this.lruList.RemoveLast();
					}
				}
			}
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x000632F0 File Offset: 0x000614F0
		public object Lookup(string lookupKey)
		{
			if (lookupKey == null || lookupKey.Length == 0 || this.lruList.Count == 0)
			{
				return null;
			}
			LinkedListNode<PrefixLookup.PrefixValuePair> linkedListNode = null;
			LinkedList<PrefixLookup.PrefixValuePair> linkedList = this.lruList;
			lock (linkedList)
			{
				int num = 0;
				for (LinkedListNode<PrefixLookup.PrefixValuePair> linkedListNode2 = this.lruList.First; linkedListNode2 != null; linkedListNode2 = linkedListNode2.Next)
				{
					string prefix = linkedListNode2.Value.prefix;
					if (prefix.Length > num && lookupKey.StartsWith(prefix))
					{
						num = prefix.Length;
						linkedListNode = linkedListNode2;
						if (num == lookupKey.Length)
						{
							break;
						}
					}
				}
				if (linkedListNode != null && linkedListNode != this.lruList.First)
				{
					this.lruList.Remove(linkedListNode);
					this.lruList.AddFirst(linkedListNode);
				}
			}
			if (linkedListNode == null)
			{
				return null;
			}
			return linkedListNode.Value.value;
		}

		// Token: 0x040014FD RID: 5373
		private const int defaultCapacity = 100;

		// Token: 0x040014FE RID: 5374
		private volatile int capacity;

		// Token: 0x040014FF RID: 5375
		private readonly LinkedList<PrefixLookup.PrefixValuePair> lruList = new LinkedList<PrefixLookup.PrefixValuePair>();

		// Token: 0x02000752 RID: 1874
		private class PrefixValuePair
		{
			// Token: 0x060041D4 RID: 16852 RVA: 0x0011157B File Offset: 0x0010F77B
			public PrefixValuePair(string pre, object val)
			{
				this.prefix = pre;
				this.value = val;
			}

			// Token: 0x040031EE RID: 12782
			public string prefix;

			// Token: 0x040031EF RID: 12783
			public object value;
		}
	}
}
