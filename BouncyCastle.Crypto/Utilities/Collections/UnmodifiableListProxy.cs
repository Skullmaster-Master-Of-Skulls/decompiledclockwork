using System;
using System.Collections;

namespace Org.BouncyCastle.Utilities.Collections
{
	// Token: 0x02000621 RID: 1569
	public class UnmodifiableListProxy : UnmodifiableList
	{
		// Token: 0x06003184 RID: 12676 RVA: 0x0010BB00 File Offset: 0x0010AB00
		public UnmodifiableListProxy(IList l)
		{
			this.l = l;
		}

		// Token: 0x06003185 RID: 12677 RVA: 0x0010BB1C File Offset: 0x0010AB1C
		public override bool Contains(object o)
		{
			return this.l.Contains(o);
		}

		// Token: 0x06003186 RID: 12678 RVA: 0x0010BB38 File Offset: 0x0010AB38
		public override void CopyTo(Array array, int index)
		{
			this.l.CopyTo(array, index);
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06003187 RID: 12679 RVA: 0x0010BB54 File Offset: 0x0010AB54
		public override int Count
		{
			get
			{
				return this.l.Count;
			}
		}

		// Token: 0x06003188 RID: 12680 RVA: 0x0010BB6C File Offset: 0x0010AB6C
		public override IEnumerator GetEnumerator()
		{
			return this.l.GetEnumerator();
		}

		// Token: 0x06003189 RID: 12681 RVA: 0x0010BB84 File Offset: 0x0010AB84
		public override int IndexOf(object o)
		{
			return this.l.IndexOf(o);
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x0600318A RID: 12682 RVA: 0x0010BBA0 File Offset: 0x0010ABA0
		public override bool IsFixedSize
		{
			get
			{
				return this.l.IsFixedSize;
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x0600318B RID: 12683 RVA: 0x0010BBB8 File Offset: 0x0010ABB8
		public override bool IsSynchronized
		{
			get
			{
				return this.l.IsSynchronized;
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x0600318C RID: 12684 RVA: 0x0010BBD0 File Offset: 0x0010ABD0
		public override object SyncRoot
		{
			get
			{
				return this.l.SyncRoot;
			}
		}

		// Token: 0x0600318D RID: 12685 RVA: 0x0010BBE8 File Offset: 0x0010ABE8
		protected override object GetValue(int i)
		{
			return this.l[i];
		}

		// Token: 0x04001835 RID: 6197
		private readonly IList l;
	}
}
