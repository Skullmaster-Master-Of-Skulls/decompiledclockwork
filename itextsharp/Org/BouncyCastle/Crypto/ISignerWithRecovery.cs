using System;

namespace Org.BouncyCastle.Crypto
{
	/// Signer with message recovery.
	// Token: 0x0200018A RID: 394
	public interface ISignerWithRecovery : ISigner
	{
		/// Returns true if the signer has recovered the full message as
		/// part of signature verification.
		///
		/// @return true if full message recovered.
		// Token: 0x06000F4F RID: 3919
		bool HasFullMessage();

		/// Returns a reference to what message was recovered (if any).
		///
		/// @return full/partial message, null if nothing.
		// Token: 0x06000F50 RID: 3920
		byte[] GetRecoveredMessage();
	}
}
