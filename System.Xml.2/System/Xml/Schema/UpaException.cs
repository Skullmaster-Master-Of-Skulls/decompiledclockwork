using System;

namespace System.Xml.Schema
{
	// Token: 0x020001EA RID: 490
	internal class UpaException : Exception
	{
		// Token: 0x06002081 RID: 8321 RVA: 0x000B263C File Offset: 0x000B083C
		public UpaException(object particle1, object particle2)
		{
			this.particle1 = particle1;
			this.particle2 = particle2;
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06002082 RID: 8322 RVA: 0x000B2652 File Offset: 0x000B0852
		public object Particle1
		{
			get
			{
				return this.particle1;
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06002083 RID: 8323 RVA: 0x000B265A File Offset: 0x000B085A
		public object Particle2
		{
			get
			{
				return this.particle2;
			}
		}

		// Token: 0x04000DAF RID: 3503
		private object particle1;

		// Token: 0x04000DB0 RID: 3504
		private object particle2;
	}
}
