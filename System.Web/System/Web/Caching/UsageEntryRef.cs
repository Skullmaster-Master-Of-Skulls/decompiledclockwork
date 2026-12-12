using System;

namespace System.Web.Caching
{
	// Token: 0x0200089F RID: 2207
	internal struct UsageEntryRef
	{
		// Token: 0x0600675B RID: 26459 RVA: 0x0016E2E5 File Offset: 0x0016C4E5
		internal UsageEntryRef(int pageIndex, int entryIndex)
		{
			this._ref = (uint)((pageIndex << 8) | (entryIndex & 255));
		}

		// Token: 0x0600675C RID: 26460 RVA: 0x0016E2F8 File Offset: 0x0016C4F8
		public override bool Equals(object value)
		{
			return value is UsageEntryRef && this._ref == ((UsageEntryRef)value)._ref;
		}

		// Token: 0x0600675D RID: 26461 RVA: 0x0016E317 File Offset: 0x0016C517
		public static bool operator ==(UsageEntryRef r1, UsageEntryRef r2)
		{
			return r1._ref == r2._ref;
		}

		// Token: 0x0600675E RID: 26462 RVA: 0x0016E327 File Offset: 0x0016C527
		public static bool operator !=(UsageEntryRef r1, UsageEntryRef r2)
		{
			return r1._ref != r2._ref;
		}

		// Token: 0x0600675F RID: 26463 RVA: 0x0016E33A File Offset: 0x0016C53A
		public override int GetHashCode()
		{
			return (int)this._ref;
		}

		// Token: 0x17001CD0 RID: 7376
		// (get) Token: 0x06006760 RID: 26464 RVA: 0x0016E344 File Offset: 0x0016C544
		internal int PageIndex
		{
			get
			{
				return (int)(this._ref >> 8);
			}
		}

		// Token: 0x17001CD1 RID: 7377
		// (get) Token: 0x06006761 RID: 26465 RVA: 0x0016E35C File Offset: 0x0016C55C
		internal int Ref1Index
		{
			get
			{
				return (int)((sbyte)(this._ref & 255U));
			}
		}

		// Token: 0x17001CD2 RID: 7378
		// (get) Token: 0x06006762 RID: 26466 RVA: 0x0016E378 File Offset: 0x0016C578
		internal int Ref2Index
		{
			get
			{
				int num = (int)((sbyte)(this._ref & 255U));
				return -num;
			}
		}

		// Token: 0x17001CD3 RID: 7379
		// (get) Token: 0x06006763 RID: 26467 RVA: 0x0016E395 File Offset: 0x0016C595
		internal bool IsRef1
		{
			get
			{
				return (sbyte)(this._ref & 255U) > 0;
			}
		}

		// Token: 0x17001CD4 RID: 7380
		// (get) Token: 0x06006764 RID: 26468 RVA: 0x0016E3A7 File Offset: 0x0016C5A7
		internal bool IsRef2
		{
			get
			{
				return (sbyte)(this._ref & 255U) < 0;
			}
		}

		// Token: 0x17001CD5 RID: 7381
		// (get) Token: 0x06006765 RID: 26469 RVA: 0x0016E3B9 File Offset: 0x0016C5B9
		internal bool IsInvalid
		{
			get
			{
				return this._ref == 0U;
			}
		}

		// Token: 0x04003583 RID: 13699
		internal static readonly UsageEntryRef INVALID = new UsageEntryRef(0, 0);

		// Token: 0x04003584 RID: 13700
		private const uint ENTRY_MASK = 255U;

		// Token: 0x04003585 RID: 13701
		private const uint PAGE_MASK = 4294967040U;

		// Token: 0x04003586 RID: 13702
		private const int PAGE_SHIFT = 8;

		// Token: 0x04003587 RID: 13703
		private uint _ref;
	}
}
