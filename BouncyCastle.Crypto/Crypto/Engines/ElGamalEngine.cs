using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x02000314 RID: 788
	public class ElGamalEngine : IAsymmetricBlockCipher
	{
		// Token: 0x170003DA RID: 986
		// (get) Token: 0x0600146E RID: 5230 RVA: 0x0006BF30 File Offset: 0x0006AF30
		public virtual string AlgorithmName
		{
			get
			{
				return "ElGamal";
			}
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x0006BF44 File Offset: 0x0006AF44
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (parameters is ParametersWithRandom)
			{
				ParametersWithRandom parametersWithRandom = (ParametersWithRandom)parameters;
				this.key = (ElGamalKeyParameters)parametersWithRandom.Parameters;
				this.random = parametersWithRandom.Random;
			}
			else
			{
				this.key = (ElGamalKeyParameters)parameters;
				this.random = new SecureRandom();
			}
			this.forEncryption = forEncryption;
			this.bitSize = this.key.Parameters.P.BitLength;
			if (forEncryption)
			{
				if (!(this.key is ElGamalPublicKeyParameters))
				{
					throw new ArgumentException("ElGamalPublicKeyParameters are required for encryption.");
				}
			}
			else if (!(this.key is ElGamalPrivateKeyParameters))
			{
				throw new ArgumentException("ElGamalPrivateKeyParameters are required for decryption.");
			}
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x0006BFEC File Offset: 0x0006AFEC
		public virtual int GetInputBlockSize()
		{
			if (this.forEncryption)
			{
				return (this.bitSize - 1) / 8;
			}
			return 2 * ((this.bitSize + 7) / 8);
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x0006C018 File Offset: 0x0006B018
		public virtual int GetOutputBlockSize()
		{
			if (this.forEncryption)
			{
				return 2 * ((this.bitSize + 7) / 8);
			}
			return (this.bitSize - 1) / 8;
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x0006C044 File Offset: 0x0006B044
		public virtual byte[] ProcessBlock(byte[] input, int inOff, int length)
		{
			if (this.key == null)
			{
				throw new InvalidOperationException("ElGamal engine not initialised");
			}
			int num = (this.forEncryption ? ((this.bitSize - 1 + 7) / 8) : this.GetInputBlockSize());
			if (length > num)
			{
				throw new DataLengthException("input too large for ElGamal cipher.\n");
			}
			BigInteger p = this.key.Parameters.P;
			byte[] array;
			if (this.key is ElGamalPrivateKeyParameters)
			{
				int num2 = length / 2;
				BigInteger bigInteger = new BigInteger(1, input, inOff, num2);
				BigInteger bigInteger2 = new BigInteger(1, input, inOff + num2, num2);
				ElGamalPrivateKeyParameters elGamalPrivateKeyParameters = (ElGamalPrivateKeyParameters)this.key;
				BigInteger bigInteger3 = bigInteger.ModPow(p.Subtract(BigInteger.One).Subtract(elGamalPrivateKeyParameters.X), p).Multiply(bigInteger2).Mod(p);
				array = bigInteger3.ToByteArrayUnsigned();
			}
			else
			{
				BigInteger bigInteger4 = new BigInteger(1, input, inOff, length);
				if (bigInteger4.BitLength >= p.BitLength)
				{
					throw new DataLengthException("input too large for ElGamal cipher.\n");
				}
				ElGamalPublicKeyParameters elGamalPublicKeyParameters = (ElGamalPublicKeyParameters)this.key;
				BigInteger bigInteger5 = p.Subtract(BigInteger.Two);
				BigInteger bigInteger6;
				do
				{
					bigInteger6 = new BigInteger(p.BitLength, this.random);
				}
				while (bigInteger6.SignValue == 0 || bigInteger6.CompareTo(bigInteger5) > 0);
				BigInteger g = this.key.Parameters.G;
				BigInteger bigInteger7 = g.ModPow(bigInteger6, p);
				BigInteger bigInteger8 = bigInteger4.Multiply(elGamalPublicKeyParameters.Y.ModPow(bigInteger6, p)).Mod(p);
				array = new byte[this.GetOutputBlockSize()];
				byte[] array2 = bigInteger7.ToByteArrayUnsigned();
				byte[] array3 = bigInteger8.ToByteArrayUnsigned();
				array2.CopyTo(array, array.Length / 2 - array2.Length);
				array3.CopyTo(array, array.Length - array3.Length);
			}
			return array;
		}

		// Token: 0x04000CA5 RID: 3237
		private ElGamalKeyParameters key;

		// Token: 0x04000CA6 RID: 3238
		private SecureRandom random;

		// Token: 0x04000CA7 RID: 3239
		private bool forEncryption;

		// Token: 0x04000CA8 RID: 3240
		private int bitSize;
	}
}
