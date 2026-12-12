using System;
using System.Collections;

namespace Org.BouncyCastle.Utilities.Collections
{
	// Token: 0x0200061F RID: 1567
	public class UnmodifiableDictionaryProxy : UnmodifiableDictionary
	{
		// Token: 0x06003167 RID: 12647 RVA: 0x0010B938 File Offset: 0x0010A938
		public UnmodifiableDictionaryProxy(IDictionary d)
		{
			this.d = d;
		}

		// Token: 0x06003168 RID: 12648 RVA: 0x0010B954 File Offset: 0x0010A954
		public override bool Contains(object k)
		{
			return this.d.Contains(k);
		}

		// Token: 0x06003169 RID: 12649 RVA: 0x0010B970 File Offset: 0x0010A970
		public override void CopyTo(Array array, int index)
		{
			this.d.CopyTo(array, index);
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x0600316A RID: 12650 RVA: 0x0010B98C File Offset: 0x0010A98C
		public override int Count
		{
			get
			{
				return this.d.Count;
			}
		}

		// Token: 0x0600316B RID: 12651 RVA: 0x0010B9A4 File Offset: 0x0010A9A4
		public override IDictionaryEnumerator GetEnumerator()
		{
			return this.d.GetEnumerator();
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x0600316C RID: 12652 RVA: 0x0010B9BC File Offset: 0x0010A9BC
		public override bool IsFixedSize
		{
			get
			{
				return this.d.IsFixedSize;
			}
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x0600316D RID: 12653 RVA: 0x0010B9D4 File Offset: 0x0010A9D4
		public override bool IsSynchronized
		{
			get
			{
				return this.d.IsSynchronized;
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x0600316E RID: 12654 RVA: 0x0010B9EC File Offset: 0x0010A9EC
		public override object SyncRoot
		{
			get
			{
				return this.d.SyncRoot;
			}
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x0600316F RID: 12655 RVA: 0x0010BA04 File Offset: 0x0010AA04
		public override ICollection Keys
		{
			get
			{
				return this.d.Keys;
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06003170 RID: 12656 RVA: 0x0010BA1C File Offset: 0x0010AA1C
		public override ICollection Values
		{
			get
			{
				return this.d.Values;
			}
		}

		// Token: 0x06003171 RID: 12657 RVA: 0x0010BA34 File Offset: 0x0010AA34
		protected override object GetValue(object k)
		{
			return this.d[k];
		}

		// Token: 0x04001834 RID: 6196
		private readonly IDictionary d;
	}
}
