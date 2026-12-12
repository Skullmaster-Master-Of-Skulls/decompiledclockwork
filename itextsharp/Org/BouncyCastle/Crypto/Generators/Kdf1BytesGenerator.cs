using System;

namespace Org.BouncyCastle.Crypto.Generators
{
	/// KFD2 generator for derived keys and ivs as defined by IEEE P1363a/ISO 18033
	/// <br />
	/// This implementation is based on IEEE P1363/ISO 18033.
	// Token: 0x0200054F RID: 1359
	public class Kdf1BytesGenerator : BaseKdfBytesGenerator
	{
		/// Construct a KDF1 byte generator.
		///
		/// @param digest the digest to be used as the source of derived keys.
		// Token: 0x06002EB8 RID: 11960 RVA: 0x00120223 File Offset: 0x0011F223
		public Kdf1BytesGenerator(IDigest digest)
			: base(0, digest)
		{
		}
	}
}
