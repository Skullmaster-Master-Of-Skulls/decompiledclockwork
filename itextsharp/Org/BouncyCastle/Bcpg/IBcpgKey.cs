using System;

namespace Org.BouncyCastle.Bcpg
{
	/// <remarks>Base interface for a PGP key.</remarks>
	// Token: 0x02000097 RID: 151
	public interface IBcpgKey
	{
		/// <summary>
		/// The base format for this key - in the case of the symmetric keys it will generally
		/// be raw indicating that the key is just a straight byte representation, for an asymmetric
		/// key the format will be PGP, indicating the key is a string of MPIs encoded in PGP format.
		/// </summary>
		/// <returns>"RAW" or "PGP".</returns>
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060004D6 RID: 1238
		string Format { get; }
	}
}
