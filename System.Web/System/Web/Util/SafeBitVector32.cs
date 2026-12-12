using System;
using System.Threading;

namespace System.Web.Util
{
	// Token: 0x0200021B RID: 539
	[Serializable]
	internal struct SafeBitVector32
	{
		// Token: 0x060019FC RID: 6652 RVA: 0x00051274 File Offset: 0x0004F474
		internal SafeBitVector32(int data)
		{
			this._data = data;
		}

		// Token: 0x1700076C RID: 1900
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

		// Token: 0x060019FF RID: 6655 RVA: 0x000512D4 File Offset: 0x0004F4D4
		internal bool ChangeValue(int bit, bool value)
		{
			for (;;)
			{
				int data = this._data;
				int num;
				if (value)
				{
					num = data | bit;
				}
				else
				{
					num = data & ~bit;
				}
				if (data == num)
				{
					break;
				}
				int num2 = Interlocked.CompareExchange(ref this._data, num, data);
				if (num2 == data)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04001808 RID: 6152
		private volatile int _data;
	}
}
