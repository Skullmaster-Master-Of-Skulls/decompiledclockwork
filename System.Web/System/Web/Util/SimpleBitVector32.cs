using System;

namespace System.Web.Util
{
	// Token: 0x0200021E RID: 542
	[Serializable]
	internal struct SimpleBitVector32
	{
		// Token: 0x06001A0C RID: 6668 RVA: 0x00051984 File Offset: 0x0004FB84
		internal SimpleBitVector32(int data)
		{
			this.data = data;
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06001A0D RID: 6669 RVA: 0x0005198D File Offset: 0x0004FB8D
		// (set) Token: 0x06001A0E RID: 6670 RVA: 0x00051984 File Offset: 0x0004FB84
		internal int IntegerValue
		{
			get
			{
				return this.data;
			}
			set
			{
				this.data = value;
			}
		}

		// Token: 0x1700076E RID: 1902
		internal bool this[int bit]
		{
			get
			{
				return (this.data & bit) == bit;
			}
			set
			{
				int num = this.data;
				if (value)
				{
					this.data = num | bit;
					return;
				}
				this.data = num & ~bit;
			}
		}

		// Token: 0x1700076F RID: 1903
		internal int this[int mask, int offset]
		{
			get
			{
				return (this.data & mask) >> offset;
			}
			set
			{
				this.data = (this.data & ~mask) | (value << offset);
			}
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x000519F6 File Offset: 0x0004FBF6
		internal void Set(int bit)
		{
			this.data |= bit;
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x00051A06 File Offset: 0x0004FC06
		internal void Clear(int bit)
		{
			this.data &= ~bit;
		}

		// Token: 0x04001810 RID: 6160
		private int data;
	}
}
