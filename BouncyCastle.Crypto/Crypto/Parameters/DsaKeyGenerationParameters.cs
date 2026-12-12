using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003A6 RID: 934
	public class DsaKeyGenerationParameters : KeyGenerationParameters
	{
		// Token: 0x06001942 RID: 6466 RVA: 0x0008D53C File Offset: 0x0008C53C
		public DsaKeyGenerationParameters(SecureRandom random, DsaParameters parameters)
			: base(random, parameters.P.BitLength - 1)
		{
			this.parameters = parameters;
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06001943 RID: 6467 RVA: 0x0008D564 File Offset: 0x0008C564
		public DsaParameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x04000F80 RID: 3968
		private readonly DsaParameters parameters;
	}
}
