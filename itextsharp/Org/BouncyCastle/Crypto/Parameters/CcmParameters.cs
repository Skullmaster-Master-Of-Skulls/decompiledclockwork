using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020002F4 RID: 756
	public class CcmParameters : AeadParameters
	{
		/// Base constructor.
		///
		/// @param key key to be used by underlying cipher
		/// @param macSize macSize in bits
		/// @param nonce nonce to be used
		/// @param associatedText associated text, if any
		// Token: 0x06001BCC RID: 7116 RVA: 0x000A62B8 File Offset: 0x000A52B8
		public CcmParameters(KeyParameter key, int macSize, byte[] nonce, byte[] associatedText)
			: base(key, macSize, nonce, associatedText)
		{
		}
	}
}
