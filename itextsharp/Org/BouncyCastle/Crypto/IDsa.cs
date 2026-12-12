using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto
{
	/// interface for classes implementing the Digital Signature Algorithm
	// Token: 0x020001EA RID: 490
	public interface IDsa
	{
		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06001330 RID: 4912
		string AlgorithmName { get; }

		/// initialise the signer for signature generation or signature
		/// verification.
		///
		/// @param forSigning true if we are generating a signature, false
		/// otherwise.
		/// @param param key parameters for signature generation.
		// Token: 0x06001331 RID: 4913
		void Init(bool forSigning, ICipherParameters parameters);

		/// sign the passed in message (usually the output of a hash function).
		///
		/// @param message the message to be signed.
		/// @return two big integers representing the r and s values respectively.
		// Token: 0x06001332 RID: 4914
		BigInteger[] GenerateSignature(byte[] message);

		/// verify the message message against the signature values r and s.
		///
		/// @param message the message that was supposed to have been signed.
		/// @param r the r signature value.
		/// @param s the s signature value.
		// Token: 0x06001333 RID: 4915
		bool VerifySignature(byte[] message, BigInteger r, BigInteger s);
	}
}
