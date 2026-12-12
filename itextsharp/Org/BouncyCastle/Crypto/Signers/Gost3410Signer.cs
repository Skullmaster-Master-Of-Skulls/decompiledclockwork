using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Signers
{
	/// Gost R 34.10-94 Signature Algorithm
	// Token: 0x020004BA RID: 1210
	public class Gost3410Signer : IDsa
	{
		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06002944 RID: 10564 RVA: 0x000FC1BB File Offset: 0x000FB1BB
		public string AlgorithmName
		{
			get
			{
				return "GOST3410";
			}
		}

		// Token: 0x06002945 RID: 10565 RVA: 0x000FC1C4 File Offset: 0x000FB1C4
		public void Init(bool forSigning, ICipherParameters parameters)
		{
			if (forSigning)
			{
				if (parameters is ParametersWithRandom)
				{
					ParametersWithRandom parametersWithRandom = (ParametersWithRandom)parameters;
					this.random = parametersWithRandom.Random;
					parameters = parametersWithRandom.Parameters;
				}
				else
				{
					this.random = new SecureRandom();
				}
				if (!(parameters is Gost3410PrivateKeyParameters))
				{
					throw new InvalidKeyException("GOST3410 private key required for signing");
				}
				this.key = (Gost3410PrivateKeyParameters)parameters;
				return;
			}
			else
			{
				if (!(parameters is Gost3410PublicKeyParameters))
				{
					throw new InvalidKeyException("GOST3410 public key required for signing");
				}
				this.key = (Gost3410PublicKeyParameters)parameters;
				return;
			}
		}

		/// generate a signature for the given message using the key we were
		/// initialised with. For conventional Gost3410 the message should be a Gost3411
		/// hash of the message of interest.
		///
		/// @param message the message that will be verified later.
		// Token: 0x06002946 RID: 10566 RVA: 0x000FC244 File Offset: 0x000FB244
		public BigInteger[] GenerateSignature(byte[] message)
		{
			byte[] array = new byte[message.Length];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = message[array.Length - 1 - num];
			}
			BigInteger bigInteger = new BigInteger(1, array);
			Gost3410Parameters parameters = this.key.Parameters;
			BigInteger bigInteger2;
			do
			{
				bigInteger2 = new BigInteger(parameters.Q.BitLength, this.random);
			}
			while (bigInteger2.CompareTo(parameters.Q) >= 0);
			BigInteger bigInteger3 = parameters.A.ModPow(bigInteger2, parameters.P).Mod(parameters.Q);
			BigInteger bigInteger4 = bigInteger2.Multiply(bigInteger).Add(((Gost3410PrivateKeyParameters)this.key).X.Multiply(bigInteger3)).Mod(parameters.Q);
			return new BigInteger[] { bigInteger3, bigInteger4 };
		}

		/// return true if the value r and s represent a Gost3410 signature for
		/// the passed in message for standard Gost3410 the message should be a
		/// Gost3411 hash of the real message to be verified.
		// Token: 0x06002947 RID: 10567 RVA: 0x000FC318 File Offset: 0x000FB318
		public bool VerifySignature(byte[] message, BigInteger r, BigInteger s)
		{
			byte[] array = new byte[message.Length];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = message[array.Length - 1 - num];
			}
			BigInteger bigInteger = new BigInteger(1, array);
			Gost3410Parameters parameters = this.key.Parameters;
			if (r.SignValue < 0 || parameters.Q.CompareTo(r) <= 0)
			{
				return false;
			}
			if (s.SignValue < 0 || parameters.Q.CompareTo(s) <= 0)
			{
				return false;
			}
			BigInteger bigInteger2 = bigInteger.ModPow(parameters.Q.Subtract(BigInteger.Two), parameters.Q);
			BigInteger bigInteger3 = s.Multiply(bigInteger2).Mod(parameters.Q);
			BigInteger bigInteger4 = parameters.Q.Subtract(r).Multiply(bigInteger2).Mod(parameters.Q);
			bigInteger3 = parameters.A.ModPow(bigInteger3, parameters.P);
			bigInteger4 = ((Gost3410PublicKeyParameters)this.key).Y.ModPow(bigInteger4, parameters.P);
			BigInteger bigInteger5 = bigInteger3.Multiply(bigInteger4).Mod(parameters.P).Mod(parameters.Q);
			return bigInteger5.Equals(r);
		}

		// Token: 0x04001CE5 RID: 7397
		private Gost3410KeyParameters key;

		// Token: 0x04001CE6 RID: 7398
		private SecureRandom random;
	}
}
