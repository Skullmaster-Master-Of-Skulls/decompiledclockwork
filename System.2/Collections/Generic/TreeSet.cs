using System;
using System.Runtime.Serialization;

namespace System.Collections.Generic
{
	// Token: 0x020003C7 RID: 967
	[Serializable]
	internal class TreeSet<T> : SortedSet<T>
	{
		// Token: 0x060024C4 RID: 9412 RVA: 0x000AB4AB File Offset: 0x000A96AB
		public TreeSet()
		{
		}

		// Token: 0x060024C5 RID: 9413 RVA: 0x000AB4B3 File Offset: 0x000A96B3
		public TreeSet(IComparer<T> comparer)
			: base(comparer)
		{
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x000AB4BC File Offset: 0x000A96BC
		public TreeSet(ICollection<T> collection)
			: base(collection)
		{
		}

		// Token: 0x060024C7 RID: 9415 RVA: 0x000AB4C5 File Offset: 0x000A96C5
		public TreeSet(ICollection<T> collection, IComparer<T> comparer)
			: base(collection, comparer)
		{
		}

		// Token: 0x060024C8 RID: 9416 RVA: 0x000AB4CF File Offset: 0x000A96CF
		public TreeSet(SerializationInfo siInfo, StreamingContext context)
			: base(siInfo, context)
		{
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x000AB4DC File Offset: 0x000A96DC
		internal override bool AddIfNotPresent(T item)
		{
			bool flag = base.AddIfNotPresent(item);
			if (!flag)
			{
				global::System.ThrowHelper.ThrowArgumentException(global::System.ExceptionResource.Argument_AddingDuplicate);
			}
			return flag;
		}
	}
}
