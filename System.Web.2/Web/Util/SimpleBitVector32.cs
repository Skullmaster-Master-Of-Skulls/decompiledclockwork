using System;

namespace System.Web.Util
{
	// Token: 0x02000781 RID: 1921
	[Serializable]
	internal struct SimpleBitVector32
	{
		// Token: 0x06005CBA RID: 23738 RVA: 0x00173DB8 File Offset: 0x00172DB8
		internal SimpleBitVector32(int data)
		{
			this.data = data;
		}

		// Token: 0x170017CB RID: 6091
		// (get) Token: 0x06005CBB RID: 23739 RVA: 0x00173DC1 File Offset: 0x00172DC1
		// (set) Token: 0x06005CBC RID: 23740 RVA: 0x00173DC9 File Offset: 0x00172DC9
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

		// Token: 0x170017CC RID: 6092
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

		// Token: 0x06005CBF RID: 23743 RVA: 0x00173E0B File Offset: 0x00172E0B
		internal void Set(int bit)
		{
			this.data |= bit;
		}

		// Token: 0x06005CC0 RID: 23744 RVA: 0x00173E1B File Offset: 0x00172E1B
		internal void Clear(int bit)
		{
			this.data &= ~bit;
		}

		// Token: 0x0400318E RID: 12686
		private int data;
	}
}
