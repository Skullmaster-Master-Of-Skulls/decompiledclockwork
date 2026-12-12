using System;

namespace System.Web.Caching
{
	// Token: 0x02000899 RID: 2201
	internal struct ExpiresEntryRef
	{
		// Token: 0x0600672E RID: 26414 RVA: 0x0016D02C File Offset: 0x0016B22C
		internal ExpiresEntryRef(int pageIndex, int entryIndex)
		{
			this._ref = (uint)((pageIndex << 8) | (entryIndex & 255));
		}

		// Token: 0x0600672F RID: 26415 RVA: 0x0016D03F File Offset: 0x0016B23F
		public override bool Equals(object value)
		{
			return value is ExpiresEntryRef && this._ref == ((ExpiresEntryRef)value)._ref;
		}

		// Token: 0x06006730 RID: 26416 RVA: 0x0016D05E File Offset: 0x0016B25E
		public static bool operator !=(ExpiresEntryRef r1, ExpiresEntryRef r2)
		{
			return r1._ref != r2._ref;
		}

		// Token: 0x06006731 RID: 26417 RVA: 0x0016D071 File Offset: 0x0016B271
		public static bool operator ==(ExpiresEntryRef r1, ExpiresEntryRef r2)
		{
			return r1._ref == r2._ref;
		}

		// Token: 0x06006732 RID: 26418 RVA: 0x0016D081 File Offset: 0x0016B281
		public override int GetHashCode()
		{
			return (int)this._ref;
		}

		// Token: 0x17001CCC RID: 7372
		// (get) Token: 0x06006733 RID: 26419 RVA: 0x0016D08C File Offset: 0x0016B28C
		internal int PageIndex
		{
			get
			{
				return (int)(this._ref >> 8);
			}
		}

		// Token: 0x17001CCD RID: 7373
		// (get) Token: 0x06006734 RID: 26420 RVA: 0x0016D0A4 File Offset: 0x0016B2A4
		internal int Index
		{
			get
			{
				return (int)(this._ref & 255U);
			}
		}

		// Token: 0x17001CCE RID: 7374
		// (get) Token: 0x06006735 RID: 26421 RVA: 0x0016D0BF File Offset: 0x0016B2BF
		internal bool IsInvalid
		{
			get
			{
				return this._ref == 0U;
			}
		}

		// Token: 0x04003557 RID: 13655
		internal static readonly ExpiresEntryRef INVALID = new ExpiresEntryRef(0, 0);

		// Token: 0x04003558 RID: 13656
		private const uint ENTRY_MASK = 255U;

		// Token: 0x04003559 RID: 13657
		private const uint PAGE_MASK = 4294967040U;

		// Token: 0x0400355A RID: 13658
		private const int PAGE_SHIFT = 8;

		// Token: 0x0400355B RID: 13659
		private uint _ref;
	}
}
