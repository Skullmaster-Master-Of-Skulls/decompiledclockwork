using System;

namespace Org.BouncyCastle.Utilities.Date
{
	// Token: 0x02000624 RID: 1572
	public sealed class DateTimeObject
	{
		// Token: 0x060031A6 RID: 12710 RVA: 0x0010BD70 File Offset: 0x0010AD70
		public DateTimeObject(DateTime dt)
		{
			this.dt = dt;
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x060031A7 RID: 12711 RVA: 0x0010BD8C File Offset: 0x0010AD8C
		public DateTime Value
		{
			get
			{
				return this.dt;
			}
		}

		// Token: 0x060031A8 RID: 12712 RVA: 0x0010BDA0 File Offset: 0x0010ADA0
		public override string ToString()
		{
			return this.dt.ToString();
		}

		// Token: 0x04001837 RID: 6199
		private readonly DateTime dt;
	}
}
