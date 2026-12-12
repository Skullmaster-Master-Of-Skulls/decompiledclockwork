using System;

namespace System.Configuration
{
	// Token: 0x0200008C RID: 140
	[Serializable]
	internal struct SimpleBitVector32
	{
		// Token: 0x060005C4 RID: 1476 RVA: 0x0001C4E3 File Offset: 0x0001A6E3
		internal SimpleBitVector32(int data)
		{
			this.data = data;
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x0001C4EC File Offset: 0x0001A6EC
		internal int Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x170001D7 RID: 471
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

		// Token: 0x04000340 RID: 832
		private int data;
	}
}
