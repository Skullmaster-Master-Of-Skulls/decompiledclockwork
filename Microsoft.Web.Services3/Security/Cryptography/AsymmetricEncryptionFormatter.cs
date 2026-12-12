using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x0200020A RID: 522
	public abstract class AsymmetricEncryptionFormatter : EncryptionFormatter
	{
		// Token: 0x06000F04 RID: 3844
		public abstract void SetKey(AsymmetricAlgorithm key);
	}
}
