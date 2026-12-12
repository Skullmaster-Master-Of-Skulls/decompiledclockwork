using System;
using System.Collections.Generic;

namespace System.Web.Util
{
	// Token: 0x020001D8 RID: 472
	internal struct SubscriptionQueue<T>
	{
		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06001792 RID: 6034 RVA: 0x00049DCF File Offset: 0x00047FCF
		public bool IsEmpty
		{
			get
			{
				return this._list == null || this._list.Count == 0;
			}
		}

		// Token: 0x06001793 RID: 6035 RVA: 0x00049DEC File Offset: 0x00047FEC
		public ISubscriptionToken Enqueue(T value)
		{
			if (this._list == null)
			{
				this._list = new LinkedList<T>();
			}
			LinkedListNode<T> linkedListNode = this._list.AddLast(value);
			return new SubscriptionQueue<T>.SubscriptionToken(linkedListNode);
		}

		// Token: 0x06001794 RID: 6036 RVA: 0x00049E20 File Offset: 0x00048020
		public void FireAndComplete(Action<T> action)
		{
			try
			{
				T t;
				while (this.TryDequeue(out t))
				{
					action(t);
				}
			}
			finally
			{
				this._list = null;
			}
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x00049E5C File Offset: 0x0004805C
		private bool TryDequeue(out T result)
		{
			if (this._list != null && this._list.First != null)
			{
				LinkedListNode<T> first = this._list.First;
				this._list.RemoveFirst();
				result = first.Value;
				first.Value = default(T);
				return true;
			}
			result = default(T);
			return false;
		}

		// Token: 0x0400171C RID: 5916
		private LinkedList<T> _list;

		// Token: 0x02000939 RID: 2361
		private sealed class SubscriptionToken : ISubscriptionToken
		{
			// Token: 0x0600695C RID: 26972 RVA: 0x00176F6C File Offset: 0x0017516C
			public SubscriptionToken(LinkedListNode<T> node)
			{
				this._node = node;
			}

			// Token: 0x17001D20 RID: 7456
			// (get) Token: 0x0600695D RID: 26973 RVA: 0x00176F7B File Offset: 0x0017517B
			public bool IsActive
			{
				get
				{
					return this._node.List != null;
				}
			}

			// Token: 0x0600695E RID: 26974 RVA: 0x00176F8C File Offset: 0x0017518C
			public void Unsubscribe()
			{
				if (this.IsActive)
				{
					this._node.List.Remove(this._node);
					this._node.Value = default(T);
				}
			}

			// Token: 0x04003797 RID: 14231
			private readonly LinkedListNode<T> _node;
		}
	}
}
