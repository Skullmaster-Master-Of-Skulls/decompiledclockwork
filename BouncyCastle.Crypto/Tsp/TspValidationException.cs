using System;

namespace Org.BouncyCastle.Tsp
{
	// Token: 0x02000615 RID: 1557
	[Serializable]
	public class TspValidationException : TspException
	{
		// Token: 0x0600310F RID: 12559 RVA: 0x0010AF7C File Offset: 0x00109F7C
		public TspValidationException(string message)
			: base(message)
		{
			this.failureCode = -1;
		}

		// Token: 0x06003110 RID: 12560 RVA: 0x0010AF98 File Offset: 0x00109F98
		public TspValidationException(string message, int failureCode)
			: base(message)
		{
			this.failureCode = failureCode;
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06003111 RID: 12561 RVA: 0x0010AFB4 File Offset: 0x00109FB4
		public int FailureCode
		{
			get
			{
				return this.failureCode;
			}
		}

		// Token: 0x0400182B RID: 6187
		private int failureCode;
	}
}
