using System;

namespace Org.BouncyCastle.Crypto.Generators
{
	/// KFD2 generator for derived keys and ivs as defined by IEEE P1363a/ISO 18033
	/// <br />
	/// This implementation is based on IEEE P1363/ISO 18033.
	// Token: 0x0200001D RID: 29
	public class Kdf2BytesGenerator : BaseKdfBytesGenerator
	{
		/// Construct a KDF2 bytes generator. Generates key material
		/// according to IEEE P1363 or ISO 18033 depending on the initialisation.
		///
		/// @param digest the digest to be used as the source of derived keys.
		// Token: 0x060000B7 RID: 183 RVA: 0x00006102 File Offset: 0x00005102
		public Kdf2BytesGenerator(IDigest digest)
			: base(1, digest)
		{
		}
	}
}
