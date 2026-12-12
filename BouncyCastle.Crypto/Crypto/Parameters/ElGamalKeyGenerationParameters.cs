using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003B2 RID: 946
	public class ElGamalKeyGenerationParameters : KeyGenerationParameters
	{
		// Token: 0x06001996 RID: 6550 RVA: 0x0008E204 File Offset: 0x0008D204
		public ElGamalKeyGenerationParameters(SecureRandom random, ElGamalParameters parameters)
			: base(random, ElGamalKeyGenerationParameters.GetStrength(parameters))
		{
			this.parameters = parameters;
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06001997 RID: 6551 RVA: 0x0008E228 File Offset: 0x0008D228
		public ElGamalParameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x06001998 RID: 6552 RVA: 0x0008E23C File Offset: 0x0008D23C
		internal static int GetStrength(ElGamalParameters parameters)
		{
			if (parameters.L == 0)
			{
				return parameters.P.BitLength;
			}
			return parameters.L;
		}

		// Token: 0x04000F9F RID: 3999
		private readonly ElGamalParameters parameters;
	}
}
