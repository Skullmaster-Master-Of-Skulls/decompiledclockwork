using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003C4 RID: 964
	public class NaccacheSternKeyGenerationParameters : KeyGenerationParameters
	{
		// Token: 0x060019E7 RID: 6631 RVA: 0x0008ED64 File Offset: 0x0008DD64
		public NaccacheSternKeyGenerationParameters(SecureRandom random, int strength, int certainty, int countSmallPrimes)
			: base(random, strength)
		{
			if (countSmallPrimes % 2 == 1)
			{
				throw new ArgumentException("countSmallPrimes must be a multiple of 2");
			}
			if (countSmallPrimes < 30)
			{
				throw new ArgumentException("countSmallPrimes must be >= 30 for security reasons");
			}
			this.certainty = certainty;
			this.countSmallPrimes = countSmallPrimes;
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x0008EDAC File Offset: 0x0008DDAC
		[Obsolete("Use version without 'debug' parameter")]
		public NaccacheSternKeyGenerationParameters(SecureRandom random, int strength, int certainty, int countSmallPrimes, bool debug)
			: this(random, strength, certainty, countSmallPrimes)
		{
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x060019E9 RID: 6633 RVA: 0x0008EDC4 File Offset: 0x0008DDC4
		public int Certainty
		{
			get
			{
				return this.certainty;
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x060019EA RID: 6634 RVA: 0x0008EDD8 File Offset: 0x0008DDD8
		public int CountSmallPrimes
		{
			get
			{
				return this.countSmallPrimes;
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x060019EB RID: 6635 RVA: 0x0008EDEC File Offset: 0x0008DDEC
		[Obsolete("Remove: always false")]
		public bool IsDebug
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000FC1 RID: 4033
		private readonly int certainty;

		// Token: 0x04000FC2 RID: 4034
		private readonly int countSmallPrimes;
	}
}
