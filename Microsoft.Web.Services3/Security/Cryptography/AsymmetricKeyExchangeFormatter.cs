using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x0200020B RID: 523
	public abstract class AsymmetricKeyExchangeFormatter : KeyExchangeFormatter
	{
		// Token: 0x06000F06 RID: 3846 RVA: 0x00042984 File Offset: 0x00041984
		protected AsymmetricKeyExchangeFormatter()
		{
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x0004298C File Offset: 0x0004198C
		protected AsymmetricKeyExchangeFormatter(AsymmetricAlgorithm key)
		{
			this.SetKey(key);
		}

		// Token: 0x06000F08 RID: 3848
		public abstract void SetKey(AsymmetricAlgorithm key);
	}
}
