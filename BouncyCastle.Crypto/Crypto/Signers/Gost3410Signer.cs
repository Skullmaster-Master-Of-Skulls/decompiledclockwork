using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x020003FB RID: 1019
	public class Gost3410Signer : IDsa
	{
		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001B22 RID: 6946 RVA: 0x00093BCC File Offset: 0x00092BCC
		public virtual string AlgorithmName
		{
			get
			{
				return "GOST3410";
			}
		}

		// Token: 0x06001B23 RID: 6947 RVA: 0x00093BE0 File Offset: 0x00092BE0
		public virtual void Init(bool forSigning, ICipherParameters parameters)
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

		// Token: 0x06001B24 RID: 6948 RVA: 0x00093C60 File Offset: 0x00092C60
		public virtual BigInteger[] GenerateSignature(byte[] message)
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

		// Token: 0x06001B25 RID: 6949 RVA: 0x00093D34 File Offset: 0x00092D34
		public virtual bool VerifySignature(byte[] message, BigInteger r, BigInteger s)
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

		// Token: 0x04001068 RID: 4200
		private Gost3410KeyParameters key;

		// Token: 0x04001069 RID: 4201
		private SecureRandom random;
	}
}
