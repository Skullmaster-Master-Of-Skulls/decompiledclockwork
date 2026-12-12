using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Signers
{
	/// GOST R 34.10-2001 Signature Algorithm
	// Token: 0x02000475 RID: 1141
	public class ECGost3410Signer : IDsa
	{
		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x060026D7 RID: 9943 RVA: 0x000EAD73 File Offset: 0x000E9D73
		public string AlgorithmName
		{
			get
			{
				return "ECGOST3410";
			}
		}

		// Token: 0x060026D8 RID: 9944 RVA: 0x000EAD7C File Offset: 0x000E9D7C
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
				if (!(parameters is ECPrivateKeyParameters))
				{
					throw new InvalidKeyException("EC private key required for signing");
				}
				this.key = (ECPrivateKeyParameters)parameters;
				return;
			}
			else
			{
				if (!(parameters is ECPublicKeyParameters))
				{
					throw new InvalidKeyException("EC public key required for verification");
				}
				this.key = (ECPublicKeyParameters)parameters;
				return;
			}
		}

		/// generate a signature for the given message using the key we were
		/// initialised with. For conventional GOST3410 the message should be a GOST3411
		/// hash of the message of interest.
		///
		/// @param message the message that will be verified later.
		// Token: 0x060026D9 RID: 9945 RVA: 0x000EADFC File Offset: 0x000E9DFC
		public BigInteger[] GenerateSignature(byte[] message)
		{
			byte[] array = new byte[message.Length];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = message[array.Length - 1 - num];
			}
			BigInteger bigInteger = new BigInteger(1, array);
			BigInteger n = this.key.Parameters.N;
			BigInteger bigInteger4;
			BigInteger bigInteger5;
			do
			{
				BigInteger bigInteger2;
				for (;;)
				{
					bigInteger2 = new BigInteger(n.BitLength, this.random);
					if (bigInteger2.SignValue != 0)
					{
						ECPoint ecpoint = this.key.Parameters.G.Multiply(bigInteger2);
						BigInteger bigInteger3 = ecpoint.X.ToBigInteger();
						bigInteger4 = bigInteger3.Mod(n);
						if (bigInteger4.SignValue != 0)
						{
							break;
						}
					}
				}
				BigInteger d = ((ECPrivateKeyParameters)this.key).D;
				bigInteger5 = bigInteger2.Multiply(bigInteger).Add(d.Multiply(bigInteger4)).Mod(n);
			}
			while (bigInteger5.SignValue == 0);
			return new BigInteger[] { bigInteger4, bigInteger5 };
		}

		/// return true if the value r and s represent a GOST3410 signature for
		/// the passed in message (for standard GOST3410 the message should be
		/// a GOST3411 hash of the real message to be verified).
		// Token: 0x060026DA RID: 9946 RVA: 0x000EAEF8 File Offset: 0x000E9EF8
		public bool VerifySignature(byte[] message, BigInteger r, BigInteger s)
		{
			byte[] array = new byte[message.Length];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = message[array.Length - 1 - num];
			}
			BigInteger bigInteger = new BigInteger(1, array);
			BigInteger n = this.key.Parameters.N;
			if (r.CompareTo(BigInteger.One) < 0 || r.CompareTo(n) >= 0)
			{
				return false;
			}
			if (s.CompareTo(BigInteger.One) < 0 || s.CompareTo(n) >= 0)
			{
				return false;
			}
			BigInteger bigInteger2 = bigInteger.ModInverse(n);
			BigInteger bigInteger3 = s.Multiply(bigInteger2).Mod(n);
			BigInteger bigInteger4 = n.Subtract(r).Multiply(bigInteger2).Mod(n);
			ECPoint g = this.key.Parameters.G;
			ECPoint q = ((ECPublicKeyParameters)this.key).Q;
			ECPoint ecpoint = ECAlgorithms.SumOfTwoMultiplies(g, bigInteger3, q, bigInteger4);
			BigInteger bigInteger5 = ecpoint.X.ToBigInteger().Mod(n);
			return bigInteger5.Equals(r);
		}

		// Token: 0x04001ABA RID: 6842
		private ECKeyParameters key;

		// Token: 0x04001ABB RID: 6843
		private SecureRandom random;
	}
}
