using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x0200011A RID: 282
	public interface ISigner
	{
		/// Return the name of the algorithm the signer implements.
		///
		/// @return the name of the algorithm the signer implements.
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000A83 RID: 2691
		string AlgorithmName { get; }

		/// Initialise the signer for signing or verification.
		///
		/// @param forSigning true if for signing, false otherwise
		/// @param param necessary parameters.
		// Token: 0x06000A84 RID: 2692
		void Init(bool forSigning, ICipherParameters parameters);

		/// update the internal digest with the byte b
		// Token: 0x06000A85 RID: 2693
		void Update(byte input);

		/// update the internal digest with the byte array in
		// Token: 0x06000A86 RID: 2694
		void BlockUpdate(byte[] input, int inOff, int length);

		/// Generate a signature for the message we've been loaded with using
		/// the key we were initialised with.
		// Token: 0x06000A87 RID: 2695
		byte[] GenerateSignature();

		/// return true if the internal state represents the signature described
		/// in the passed in array.
		// Token: 0x06000A88 RID: 2696
		bool VerifySignature(byte[] signature);

		/// reset the internal state
		// Token: 0x06000A89 RID: 2697
		void Reset();
	}
}
