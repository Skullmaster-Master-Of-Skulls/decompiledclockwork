using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x0200039F RID: 927
	public class DHKeyGenerationParameters : KeyGenerationParameters
	{
		// Token: 0x06001910 RID: 6416 RVA: 0x0008CDA8 File Offset: 0x0008BDA8
		public DHKeyGenerationParameters(SecureRandom random, DHParameters parameters)
			: base(random, DHKeyGenerationParameters.GetStrength(parameters))
		{
			this.parameters = parameters;
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06001911 RID: 6417 RVA: 0x0008CDCC File Offset: 0x0008BDCC
		public DHParameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x06001912 RID: 6418 RVA: 0x0008CDE0 File Offset: 0x0008BDE0
		internal static int GetStrength(DHParameters parameters)
		{
			if (parameters.L == 0)
			{
				return parameters.P.BitLength;
			}
			return parameters.L;
		}

		// Token: 0x04000F70 RID: 3952
		private readonly DHParameters parameters;
	}
}
