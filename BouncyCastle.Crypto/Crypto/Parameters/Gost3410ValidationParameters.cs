using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003BC RID: 956
	public class Gost3410ValidationParameters
	{
		// Token: 0x060019C9 RID: 6601 RVA: 0x0008E9F8 File Offset: 0x0008D9F8
		public Gost3410ValidationParameters(int x0, int c)
		{
			this.x0 = x0;
			this.c = c;
		}

		// Token: 0x060019CA RID: 6602 RVA: 0x0008EA1C File Offset: 0x0008DA1C
		public Gost3410ValidationParameters(long x0L, long cL)
		{
			this.x0L = x0L;
			this.cL = cL;
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x060019CB RID: 6603 RVA: 0x0008EA40 File Offset: 0x0008DA40
		public int C
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x060019CC RID: 6604 RVA: 0x0008EA54 File Offset: 0x0008DA54
		public int X0
		{
			get
			{
				return this.x0;
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x060019CD RID: 6605 RVA: 0x0008EA68 File Offset: 0x0008DA68
		public long CL
		{
			get
			{
				return this.cL;
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060019CE RID: 6606 RVA: 0x0008EA7C File Offset: 0x0008DA7C
		public long X0L
		{
			get
			{
				return this.x0L;
			}
		}

		// Token: 0x060019CF RID: 6607 RVA: 0x0008EA90 File Offset: 0x0008DA90
		public override bool Equals(object obj)
		{
			Gost3410ValidationParameters gost3410ValidationParameters = obj as Gost3410ValidationParameters;
			return gost3410ValidationParameters != null && gost3410ValidationParameters.c == this.c && gost3410ValidationParameters.x0 == this.x0 && gost3410ValidationParameters.cL == this.cL && gost3410ValidationParameters.x0L == this.x0L;
		}

		// Token: 0x060019D0 RID: 6608 RVA: 0x0008EAE4 File Offset: 0x0008DAE4
		public override int GetHashCode()
		{
			return this.c.GetHashCode() ^ this.x0.GetHashCode() ^ this.cL.GetHashCode() ^ this.x0L.GetHashCode();
		}

		// Token: 0x04000FB0 RID: 4016
		private int x0;

		// Token: 0x04000FB1 RID: 4017
		private int c;

		// Token: 0x04000FB2 RID: 4018
		private long x0L;

		// Token: 0x04000FB3 RID: 4019
		private long cL;
	}
}
