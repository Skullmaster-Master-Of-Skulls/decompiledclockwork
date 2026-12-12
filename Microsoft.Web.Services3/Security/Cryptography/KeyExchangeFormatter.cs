using System;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000204 RID: 516
	public abstract class KeyExchangeFormatter
	{
		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000EDE RID: 3806
		public abstract string AlgorithmURI { get; }

		// Token: 0x06000EDF RID: 3807
		public abstract byte[] DecryptKey(byte[] cipherKey);

		// Token: 0x06000EE0 RID: 3808
		public abstract byte[] EncryptKey(byte[] plainKey);

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000EE1 RID: 3809 RVA: 0x000422F4 File Offset: 0x000412F4
		// (set) Token: 0x06000EE2 RID: 3810 RVA: 0x000422F7 File Offset: 0x000412F7
		public virtual string Parameters
		{
			get
			{
				return null;
			}
			set
			{
				if (value != null && value.Length != 0)
				{
					throw new NotSupportedException(SR.GetString("WSE2102"));
				}
			}
		}
	}
}
