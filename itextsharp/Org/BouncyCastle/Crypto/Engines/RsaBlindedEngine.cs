using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	/// this does your basic RSA algorithm with blinding
	// Token: 0x020005AA RID: 1450
	public class RsaBlindedEngine : IAsymmetricBlockCipher
	{
		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06003206 RID: 12806 RVA: 0x0013786E File Offset: 0x0013686E
		public string AlgorithmName
		{
			get
			{
				return "RSA";
			}
		}

		/// initialise the RSA engine.
		///
		/// @param forEncryption true if we are encrypting, false otherwise.
		/// @param param the necessary RSA key parameters.
		// Token: 0x06003207 RID: 12807 RVA: 0x00137878 File Offset: 0x00136878
		public void Init(bool forEncryption, ICipherParameters param)
		{
			this.core.Init(forEncryption, param);
			if (param is ParametersWithRandom)
			{
				ParametersWithRandom parametersWithRandom = (ParametersWithRandom)param;
				this.key = (RsaKeyParameters)parametersWithRandom.Parameters;
				this.random = parametersWithRandom.Random;
				return;
			}
			this.key = (RsaKeyParameters)param;
			this.random = new SecureRandom();
		}

		/// Return the maximum size for an input block to this engine.
		/// For RSA this is always one byte less than the key size on
		/// encryption, and the same length as the key size on decryption.
		///
		/// @return maximum size for an input block.
		// Token: 0x06003208 RID: 12808 RVA: 0x001378D6 File Offset: 0x001368D6
		public int GetInputBlockSize()
		{
			return this.core.GetInputBlockSize();
		}

		/// Return the maximum size for an output block to this engine.
		/// For RSA this is always one byte less than the key size on
		/// decryption, and the same length as the key size on encryption.
		///
		/// @return maximum size for an output block.
		// Token: 0x06003209 RID: 12809 RVA: 0x001378E3 File Offset: 0x001368E3
		public int GetOutputBlockSize()
		{
			return this.core.GetOutputBlockSize();
		}

		/// Process a single block using the basic RSA algorithm.
		///
		/// @param inBuf the input array.
		/// @param inOff the offset into the input buffer where the data starts.
		/// @param inLen the length of the data to be processed.
		/// @return the result of the RSA process.
		/// @exception DataLengthException the input block is too large.
		// Token: 0x0600320A RID: 12810 RVA: 0x001378F0 File Offset: 0x001368F0
		public byte[] ProcessBlock(byte[] inBuf, int inOff, int inLen)
		{
			if (this.key == null)
			{
				throw new InvalidOperationException("RSA engine not initialised");
			}
			BigInteger bigInteger = this.core.ConvertInput(inBuf, inOff, inLen);
			BigInteger bigInteger6;
			if (this.key is RsaPrivateCrtKeyParameters)
			{
				RsaPrivateCrtKeyParameters rsaPrivateCrtKeyParameters = (RsaPrivateCrtKeyParameters)this.key;
				BigInteger publicExponent = rsaPrivateCrtKeyParameters.PublicExponent;
				if (publicExponent != null)
				{
					BigInteger modulus = rsaPrivateCrtKeyParameters.Modulus;
					BigInteger bigInteger2 = BigIntegers.CreateRandomInRange(BigInteger.One, modulus.Subtract(BigInteger.One), this.random);
					BigInteger bigInteger3 = bigInteger2.ModPow(publicExponent, modulus).Multiply(bigInteger).Mod(modulus);
					BigInteger bigInteger4 = this.core.ProcessBlock(bigInteger3);
					BigInteger bigInteger5 = bigInteger2.ModInverse(modulus);
					bigInteger6 = bigInteger4.Multiply(bigInteger5).Mod(modulus);
				}
				else
				{
					bigInteger6 = this.core.ProcessBlock(bigInteger);
				}
			}
			else
			{
				bigInteger6 = this.core.ProcessBlock(bigInteger);
			}
			return this.core.ConvertOutput(bigInteger6);
		}

		// Token: 0x04002258 RID: 8792
		private readonly RsaCoreEngine core = new RsaCoreEngine();

		// Token: 0x04002259 RID: 8793
		private RsaKeyParameters key;

		// Token: 0x0400225A RID: 8794
		private SecureRandom random;
	}
}
