using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003A8 RID: 936
	public class DsaParameterGenerationParameters
	{
		// Token: 0x06001949 RID: 6473 RVA: 0x0008D628 File Offset: 0x0008C628
		public DsaParameterGenerationParameters(int L, int N, int certainty, SecureRandom random)
			: this(L, N, certainty, random, -1)
		{
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x0008D644 File Offset: 0x0008C644
		public DsaParameterGenerationParameters(int L, int N, int certainty, SecureRandom random, int usageIndex)
		{
			this.l = L;
			this.n = N;
			this.certainty = certainty;
			this.random = random;
			this.usageIndex = usageIndex;
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x0600194B RID: 6475 RVA: 0x0008D67C File Offset: 0x0008C67C
		public virtual int L
		{
			get
			{
				return this.l;
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x0600194C RID: 6476 RVA: 0x0008D690 File Offset: 0x0008C690
		public virtual int N
		{
			get
			{
				return this.n;
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x0600194D RID: 6477 RVA: 0x0008D6A4 File Offset: 0x0008C6A4
		public virtual int UsageIndex
		{
			get
			{
				return this.usageIndex;
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x0600194E RID: 6478 RVA: 0x0008D6B8 File Offset: 0x0008C6B8
		public virtual int Certainty
		{
			get
			{
				return this.certainty;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x0600194F RID: 6479 RVA: 0x0008D6CC File Offset: 0x0008C6CC
		public virtual SecureRandom Random
		{
			get
			{
				return this.random;
			}
		}

		// Token: 0x04000F82 RID: 3970
		public const int DigitalSignatureUsage = 1;

		// Token: 0x04000F83 RID: 3971
		public const int KeyEstablishmentUsage = 2;

		// Token: 0x04000F84 RID: 3972
		private readonly int l;

		// Token: 0x04000F85 RID: 3973
		private readonly int n;

		// Token: 0x04000F86 RID: 3974
		private readonly int certainty;

		// Token: 0x04000F87 RID: 3975
		private readonly SecureRandom random;

		// Token: 0x04000F88 RID: 3976
		private readonly int usageIndex;
	}
}
