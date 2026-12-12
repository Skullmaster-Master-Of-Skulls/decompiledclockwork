using System;
using System.Collections;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x0200031B RID: 795
	public class NaccacheSternEngine : IAsymmetricBlockCipher
	{
		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x060014C3 RID: 5315 RVA: 0x0006E850 File Offset: 0x0006D850
		public string AlgorithmName
		{
			get
			{
				return "NaccacheStern";
			}
		}

		// Token: 0x060014C4 RID: 5316 RVA: 0x0006E864 File Offset: 0x0006D864
		public virtual void Init(bool forEncryption, ICipherParameters parameters)
		{
			this.forEncryption = forEncryption;
			if (parameters is ParametersWithRandom)
			{
				parameters = ((ParametersWithRandom)parameters).Parameters;
			}
			this.key = (NaccacheSternKeyParameters)parameters;
			if (!this.forEncryption)
			{
				NaccacheSternPrivateKeyParameters naccacheSternPrivateKeyParameters = (NaccacheSternPrivateKeyParameters)this.key;
				IList smallPrimesList = naccacheSternPrivateKeyParameters.SmallPrimesList;
				this.lookup = new IList[smallPrimesList.Count];
				for (int i = 0; i < smallPrimesList.Count; i++)
				{
					BigInteger bigInteger = (BigInteger)smallPrimesList[i];
					int intValue = bigInteger.IntValue;
					this.lookup[i] = Platform.CreateArrayList(intValue);
					this.lookup[i].Add(BigInteger.One);
					BigInteger bigInteger2 = BigInteger.Zero;
					for (int j = 1; j < intValue; j++)
					{
						bigInteger2 = bigInteger2.Add(naccacheSternPrivateKeyParameters.PhiN);
						BigInteger bigInteger3 = bigInteger2.Divide(bigInteger);
						this.lookup[i].Add(naccacheSternPrivateKeyParameters.G.ModPow(bigInteger3, naccacheSternPrivateKeyParameters.Modulus));
					}
				}
			}
		}

		// Token: 0x170003E3 RID: 995
		// (set) Token: 0x060014C5 RID: 5317 RVA: 0x0006E968 File Offset: 0x0006D968
		[Obsolete("Remove: no longer used")]
		public virtual bool Debug
		{
			set
			{
			}
		}

		// Token: 0x060014C6 RID: 5318 RVA: 0x0006E978 File Offset: 0x0006D978
		public virtual int GetInputBlockSize()
		{
			if (this.forEncryption)
			{
				return (this.key.LowerSigmaBound + 7) / 8 - 1;
			}
			return this.key.Modulus.BitLength / 8 + 1;
		}

		// Token: 0x060014C7 RID: 5319 RVA: 0x0006E9B4 File Offset: 0x0006D9B4
		public virtual int GetOutputBlockSize()
		{
			if (this.forEncryption)
			{
				return this.key.Modulus.BitLength / 8 + 1;
			}
			return (this.key.LowerSigmaBound + 7) / 8 - 1;
		}

		// Token: 0x060014C8 RID: 5320 RVA: 0x0006E9F0 File Offset: 0x0006D9F0
		public virtual byte[] ProcessBlock(byte[] inBytes, int inOff, int length)
		{
			if (this.key == null)
			{
				throw new InvalidOperationException("NaccacheStern engine not initialised");
			}
			if (length > this.GetInputBlockSize() + 1)
			{
				throw new DataLengthException("input too large for Naccache-Stern cipher.\n");
			}
			if (!this.forEncryption && length < this.GetInputBlockSize())
			{
				throw new InvalidCipherTextException("BlockLength does not match modulus for Naccache-Stern cipher.\n");
			}
			BigInteger bigInteger = new BigInteger(1, inBytes, inOff, length);
			byte[] array;
			if (this.forEncryption)
			{
				array = this.Encrypt(bigInteger);
			}
			else
			{
				IList list = Platform.CreateArrayList();
				NaccacheSternPrivateKeyParameters naccacheSternPrivateKeyParameters = (NaccacheSternPrivateKeyParameters)this.key;
				IList smallPrimesList = naccacheSternPrivateKeyParameters.SmallPrimesList;
				for (int i = 0; i < smallPrimesList.Count; i++)
				{
					BigInteger bigInteger2 = bigInteger.ModPow(naccacheSternPrivateKeyParameters.PhiN.Divide((BigInteger)smallPrimesList[i]), naccacheSternPrivateKeyParameters.Modulus);
					IList list2 = this.lookup[i];
					if (this.lookup[i].Count != ((BigInteger)smallPrimesList[i]).IntValue)
					{
						throw new InvalidCipherTextException(string.Concat(new object[]
						{
							"Error in lookup Array for ",
							((BigInteger)smallPrimesList[i]).IntValue,
							": Size mismatch. Expected ArrayList with length ",
							((BigInteger)smallPrimesList[i]).IntValue,
							" but found ArrayList of length ",
							this.lookup[i].Count
						}));
					}
					int num = list2.IndexOf(bigInteger2);
					if (num == -1)
					{
						throw new InvalidCipherTextException("Lookup failed");
					}
					list.Add(BigInteger.ValueOf((long)num));
				}
				BigInteger bigInteger3 = NaccacheSternEngine.chineseRemainder(list, smallPrimesList);
				array = bigInteger3.ToByteArray();
			}
			return array;
		}

		// Token: 0x060014C9 RID: 5321 RVA: 0x0006EBA8 File Offset: 0x0006DBA8
		public virtual byte[] Encrypt(BigInteger plain)
		{
			byte[] array = new byte[this.key.Modulus.BitLength / 8 + 1];
			byte[] array2 = this.key.G.ModPow(plain, this.key.Modulus).ToByteArray();
			Array.Copy(array2, 0, array, array.Length - array2.Length, array2.Length);
			return array;
		}

		// Token: 0x060014CA RID: 5322 RVA: 0x0006EC04 File Offset: 0x0006DC04
		public virtual byte[] AddCryptedBlocks(byte[] block1, byte[] block2)
		{
			if (this.forEncryption)
			{
				if (block1.Length > this.GetOutputBlockSize() || block2.Length > this.GetOutputBlockSize())
				{
					throw new InvalidCipherTextException("BlockLength too large for simple addition.\n");
				}
			}
			else if (block1.Length > this.GetInputBlockSize() || block2.Length > this.GetInputBlockSize())
			{
				throw new InvalidCipherTextException("BlockLength too large for simple addition.\n");
			}
			BigInteger bigInteger = new BigInteger(1, block1);
			BigInteger bigInteger2 = new BigInteger(1, block2);
			BigInteger bigInteger3 = bigInteger.Multiply(bigInteger2);
			bigInteger3 = bigInteger3.Mod(this.key.Modulus);
			byte[] array = new byte[this.key.Modulus.BitLength / 8 + 1];
			byte[] array2 = bigInteger3.ToByteArray();
			Array.Copy(array2, 0, array, array.Length - array2.Length, array2.Length);
			return array;
		}

		// Token: 0x060014CB RID: 5323 RVA: 0x0006ECC0 File Offset: 0x0006DCC0
		public virtual byte[] ProcessData(byte[] data)
		{
			if (data.Length > this.GetInputBlockSize())
			{
				int inputBlockSize = this.GetInputBlockSize();
				int outputBlockSize = this.GetOutputBlockSize();
				int i = 0;
				int num = 0;
				byte[] array = new byte[(data.Length / inputBlockSize + 1) * outputBlockSize];
				while (i < data.Length)
				{
					byte[] array2;
					if (i + inputBlockSize < data.Length)
					{
						array2 = this.ProcessBlock(data, i, inputBlockSize);
						i += inputBlockSize;
					}
					else
					{
						array2 = this.ProcessBlock(data, i, data.Length - i);
						i += data.Length - i;
					}
					if (array2 == null)
					{
						throw new InvalidCipherTextException("cipher returned null");
					}
					array2.CopyTo(array, num);
					num += array2.Length;
				}
				byte[] array3 = new byte[num];
				Array.Copy(array, 0, array3, 0, num);
				return array3;
			}
			return this.ProcessBlock(data, 0, data.Length);
		}

		// Token: 0x060014CC RID: 5324 RVA: 0x0006ED7C File Offset: 0x0006DD7C
		private static BigInteger chineseRemainder(IList congruences, IList primes)
		{
			BigInteger bigInteger = BigInteger.Zero;
			BigInteger bigInteger2 = BigInteger.One;
			for (int i = 0; i < primes.Count; i++)
			{
				bigInteger2 = bigInteger2.Multiply((BigInteger)primes[i]);
			}
			for (int j = 0; j < primes.Count; j++)
			{
				BigInteger bigInteger3 = (BigInteger)primes[j];
				BigInteger bigInteger4 = bigInteger2.Divide(bigInteger3);
				BigInteger bigInteger5 = bigInteger4.ModInverse(bigInteger3);
				BigInteger bigInteger6 = bigInteger4.Multiply(bigInteger5);
				bigInteger6 = bigInteger6.Multiply((BigInteger)congruences[j]);
				bigInteger = bigInteger.Add(bigInteger6);
			}
			return bigInteger.Mod(bigInteger2);
		}

		// Token: 0x04000CDE RID: 3294
		private bool forEncryption;

		// Token: 0x04000CDF RID: 3295
		private NaccacheSternKeyParameters key;

		// Token: 0x04000CE0 RID: 3296
		private IList[] lookup = null;
	}
}
