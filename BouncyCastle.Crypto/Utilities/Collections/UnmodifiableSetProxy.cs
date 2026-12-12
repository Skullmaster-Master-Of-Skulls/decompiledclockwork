using System;
using System.Collections;

namespace Org.BouncyCastle.Utilities.Collections
{
	// Token: 0x02000623 RID: 1571
	public class UnmodifiableSetProxy : UnmodifiableSet
	{
		// Token: 0x0600319D RID: 12701 RVA: 0x0010BC8C File Offset: 0x0010AC8C
		public UnmodifiableSetProxy(ISet s)
		{
			this.s = s;
		}

		// Token: 0x0600319E RID: 12702 RVA: 0x0010BCA8 File Offset: 0x0010ACA8
		public override bool Contains(object o)
		{
			return this.s.Contains(o);
		}

		// Token: 0x0600319F RID: 12703 RVA: 0x0010BCC4 File Offset: 0x0010ACC4
		public override void CopyTo(Array array, int index)
		{
			this.s.CopyTo(array, index);
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x060031A0 RID: 12704 RVA: 0x0010BCE0 File Offset: 0x0010ACE0
		public override int Count
		{
			get
			{
				return this.s.Count;
			}
		}

		// Token: 0x060031A1 RID: 12705 RVA: 0x0010BCF8 File Offset: 0x0010ACF8
		public override IEnumerator GetEnumerator()
		{
			return this.s.GetEnumerator();
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x060031A2 RID: 12706 RVA: 0x0010BD10 File Offset: 0x0010AD10
		public override bool IsEmpty
		{
			get
			{
				return this.s.IsEmpty;
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x060031A3 RID: 12707 RVA: 0x0010BD28 File Offset: 0x0010AD28
		public override bool IsFixedSize
		{
			get
			{
				return this.s.IsFixedSize;
			}
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x060031A4 RID: 12708 RVA: 0x0010BD40 File Offset: 0x0010AD40
		public override bool IsSynchronized
		{
			get
			{
				return this.s.IsSynchronized;
			}
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x060031A5 RID: 12709 RVA: 0x0010BD58 File Offset: 0x0010AD58
		public override object SyncRoot
		{
			get
			{
				return this.s.SyncRoot;
			}
		}

		// Token: 0x04001836 RID: 6198
		private readonly ISet s;
	}
}
