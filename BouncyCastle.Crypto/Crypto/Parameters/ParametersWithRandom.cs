using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003C8 RID: 968
	public class ParametersWithRandom : ICipherParameters
	{
		// Token: 0x060019F9 RID: 6649 RVA: 0x0008EF8C File Offset: 0x0008DF8C
		public ParametersWithRandom(ICipherParameters parameters, SecureRandom random)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			if (random == null)
			{
				throw new ArgumentNullException("random");
			}
			this.parameters = parameters;
			this.random = random;
		}

		// Token: 0x060019FA RID: 6650 RVA: 0x0008EFCC File Offset: 0x0008DFCC
		public ParametersWithRandom(ICipherParameters parameters)
			: this(parameters, new SecureRandom())
		{
		}

		// Token: 0x060019FB RID: 6651 RVA: 0x0008EFE8 File Offset: 0x0008DFE8
		[Obsolete("Use Random property instead")]
		public SecureRandom GetRandom()
		{
			return this.Random;
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x060019FC RID: 6652 RVA: 0x0008EFFC File Offset: 0x0008DFFC
		public SecureRandom Random
		{
			get
			{
				return this.random;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x060019FD RID: 6653 RVA: 0x0008F010 File Offset: 0x0008E010
		public ICipherParameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x04000FCA RID: 4042
		private readonly ICipherParameters parameters;

		// Token: 0x04000FCB RID: 4043
		private readonly SecureRandom random;
	}
}
