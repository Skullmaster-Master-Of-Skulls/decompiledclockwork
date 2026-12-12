using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x0200039A RID: 922
	[Obsolete("Use AeadParameters")]
	public class CcmParameters : AeadParameters
	{
		// Token: 0x060018F8 RID: 6392 RVA: 0x0008C8BC File Offset: 0x0008B8BC
		public CcmParameters(KeyParameter key, int macSize, byte[] nonce, byte[] associatedText)
			: base(key, macSize, nonce, associatedText)
		{
		}
	}
}
