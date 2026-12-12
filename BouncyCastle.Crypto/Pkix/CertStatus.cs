using System;
using Org.BouncyCastle.Utilities.Date;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x020005D2 RID: 1490
	public class CertStatus
	{
		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06002EC9 RID: 11977 RVA: 0x000F7E88 File Offset: 0x000F6E88
		// (set) Token: 0x06002ECA RID: 11978 RVA: 0x000F7E9C File Offset: 0x000F6E9C
		public DateTimeObject RevocationDate
		{
			get
			{
				return this.revocationDate;
			}
			set
			{
				this.revocationDate = value;
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06002ECB RID: 11979 RVA: 0x000F7EB0 File Offset: 0x000F6EB0
		// (set) Token: 0x06002ECC RID: 11980 RVA: 0x000F7EC4 File Offset: 0x000F6EC4
		public int Status
		{
			get
			{
				return this.status;
			}
			set
			{
				this.status = value;
			}
		}

		// Token: 0x0400171B RID: 5915
		public const int Unrevoked = 11;

		// Token: 0x0400171C RID: 5916
		public const int Undetermined = 12;

		// Token: 0x0400171D RID: 5917
		private int status = 11;

		// Token: 0x0400171E RID: 5918
		private DateTimeObject revocationDate = null;
	}
}
