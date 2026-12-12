using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto
{
	/// The basic interface that basic Diffie-Hellman implementations
	/// conforms to.
	// Token: 0x02000019 RID: 25
	public interface IBasicAgreement
	{
		/// initialise the agreement engine.
		// Token: 0x060000AB RID: 171
		void Init(ICipherParameters parameters);

		/// given a public key from a given party calculate the next
		/// message in the agreement sequence.
		// Token: 0x060000AC RID: 172
		BigInteger CalculateAgreement(ICipherParameters pubKey);
	}
}
