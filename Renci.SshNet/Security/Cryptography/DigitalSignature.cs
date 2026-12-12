using System;

namespace Renci.SshNet.Security.Cryptography
{
	/// <summary>
	/// Base class for signature implementations
	/// </summary>
	// Token: 0x0200007F RID: 127
	public abstract class DigitalSignature
	{
		/// <summary>
		/// Verifies the signature.
		/// </summary>
		/// <param name="input">The input.</param>
		/// <param name="signature">The signature.</param>
		/// <returns><c>True</c> if signature was successfully verified; otherwise <c>false</c>.</returns>
		// Token: 0x060006E4 RID: 1764
		public abstract bool Verify(byte[] input, byte[] signature);

		/// <summary>
		/// Creates the signature.
		/// </summary>
		/// <param name="input">The input.</param>
		/// <returns>Signed input data.</returns>
		// Token: 0x060006E5 RID: 1765
		public abstract byte[] Sign(byte[] input);
	}
}
