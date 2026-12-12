using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Agreement.Srp
{
	/// Generates new SRP verifier for user
	// Token: 0x0200050D RID: 1293
	public class Srp6VerifierGenerator
	{
		/// Initialises generator to create new verifiers
		/// @param N The safe prime to use (see DHParametersGenerator)
		/// @param g The group parameter to use (see DHParametersGenerator)
		/// @param digest The digest to use. The same digest type will need to be used later for the actual authentication
		/// attempt. Also note that the final session key size is dependent on the chosen digest.
		// Token: 0x06002C33 RID: 11315 RVA: 0x0010D498 File Offset: 0x0010C498
		public virtual void Init(BigInteger N, BigInteger g, IDigest digest)
		{
			this.N = N;
			this.g = g;
			this.digest = digest;
		}

		/// Creates a new SRP verifier
		/// @param salt The salt to use, generally should be large and random
		/// @param identity The user's identifying information (eg. username)
		/// @param password The user's password
		/// @return A new verifier for use in future SRP authentication
		// Token: 0x06002C34 RID: 11316 RVA: 0x0010D4B0 File Offset: 0x0010C4B0
		public virtual BigInteger GenerateVerifier(byte[] salt, byte[] identity, byte[] password)
		{
			BigInteger bigInteger = Srp6Utilities.CalculateX(this.digest, this.N, salt, identity, password);
			return this.g.ModPow(bigInteger, this.N);
		}

		// Token: 0x04001E75 RID: 7797
		protected BigInteger N;

		// Token: 0x04001E76 RID: 7798
		protected BigInteger g;

		// Token: 0x04001E77 RID: 7799
		protected IDigest digest;
	}
}
