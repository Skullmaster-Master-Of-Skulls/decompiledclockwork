using System;
using System.Globalization;

namespace System.Xml
{
	// Token: 0x02000125 RID: 293
	internal struct BinXmlSqlMoney
	{
		// Token: 0x0600147D RID: 5245 RVA: 0x00054C16 File Offset: 0x00052E16
		public BinXmlSqlMoney(int v)
		{
			this.data = (long)v;
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x00054C20 File Offset: 0x00052E20
		public BinXmlSqlMoney(long v)
		{
			this.data = v;
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x00054C2C File Offset: 0x00052E2C
		public decimal ToDecimal()
		{
			bool flag;
			ulong num;
			if (this.data < 0L)
			{
				flag = true;
				num = (ulong)(-(ulong)this.data);
			}
			else
			{
				flag = false;
				num = (ulong)this.data;
			}
			return new decimal((int)num, (int)(num >> 32), 0, flag, 4);
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x00054C68 File Offset: 0x00052E68
		public override string ToString()
		{
			return this.ToDecimal().ToString("#0.00##", CultureInfo.InvariantCulture);
		}

		// Token: 0x040005E8 RID: 1512
		private long data;
	}
}
