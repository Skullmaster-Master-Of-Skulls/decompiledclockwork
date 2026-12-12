using System;
using System.Collections;

namespace Org.BouncyCastle.Utilities.Collections
{
	// Token: 0x0200061A RID: 1562
	public interface ISet : ICollection, IEnumerable
	{
		// Token: 0x06003123 RID: 12579
		void Add(object o);

		// Token: 0x06003124 RID: 12580
		void AddAll(IEnumerable e);

		// Token: 0x06003125 RID: 12581
		void Clear();

		// Token: 0x06003126 RID: 12582
		bool Contains(object o);

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06003127 RID: 12583
		bool IsEmpty { get; }

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06003128 RID: 12584
		bool IsFixedSize { get; }

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06003129 RID: 12585
		bool IsReadOnly { get; }

		// Token: 0x0600312A RID: 12586
		void Remove(object o);

		// Token: 0x0600312B RID: 12587
		void RemoveAll(IEnumerable e);
	}
}
