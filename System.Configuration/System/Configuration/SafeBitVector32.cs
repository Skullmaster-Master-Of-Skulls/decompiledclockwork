using System;
using System.Threading;

namespace System.Configuration
{
	// Token: 0x02000086 RID: 134
	[Serializable]
	internal struct SafeBitVector32
	{
		// Token: 0x0600050D RID: 1293 RVA: 0x0001A631 File Offset: 0x00018831
		internal SafeBitVector32(int data)
		{
			this._data = data;
		}

		// Token: 0x1700017C RID: 380
		internal bool this[int bit]
		{
			get
			{
				int data = this._data;
				return (data & bit) == bit;
			}
			set
			{
				int data;
				int num2;
				do
				{
					data = this._data;
					int num;
					if (value)
					{
						num = data | bit;
					}
					else
					{
						num = data & ~bit;
					}
					num2 = Interlocked.CompareExchange(ref this._data, num, data);
				}
				while (num2 != data);
			}
		}

		// Token: 0x040002E6 RID: 742
		private volatile int _data;
	}
}
