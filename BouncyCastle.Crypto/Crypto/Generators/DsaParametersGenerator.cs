using System;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000346 RID: 838
	public class DsaParametersGenerator
	{
		// Token: 0x06001636 RID: 5686 RVA: 0x0007EF68 File Offset: 0x0007DF68
		public DsaParametersGenerator()
			: this(new Sha1Digest())
		{
		}

		// Token: 0x06001637 RID: 5687 RVA: 0x0007EF80 File Offset: 0x0007DF80
		public DsaParametersGenerator(IDigest digest)
		{
			this.digest = digest;
		}

		// Token: 0x06001638 RID: 5688 RVA: 0x0007EF9C File Offset: 0x0007DF9C
		public virtual void Init(int size, int certainty, SecureRandom random)
		{
			if (!DsaParametersGenerator.IsValidDsaStrength(size))
			{
				throw new ArgumentException("size must be from 512 - 1024 and a multiple of 64", "size");
			}
			this.use186_3 = false;
			this.L = size;
			this.N = DsaParametersGenerator.GetDefaultN(size);
			this.certainty = certainty;
			this.random = random;
		}

		// Token: 0x06001639 RID: 5689 RVA: 0x0007EFEC File Offset: 0x0007DFEC
		public virtual void Init(DsaParameterGenerationParameters parameters)
		{
			this.use186_3 = true;
			this.L = parameters.L;
			this.N = parameters.N;
			this.certainty = parameters.Certainty;
			this.random = parameters.Random;
			this.usageIndex = parameters.UsageIndex;
			if (this.L < 1024 || this.L > 3072 || this.L % 1024 != 0)
			{
				throw new ArgumentException("Values must be between 1024 and 3072 and a multiple of 1024", "L");
			}
			if (this.L == 1024 && this.N != 160)
			{
				throw new ArgumentException("N must be 160 for L = 1024");
			}
			if (this.L == 2048 && this.N != 224 && this.N != 256)
			{
				throw new ArgumentException("N must be 224 or 256 for L = 2048");
			}
			if (this.L == 3072 && this.N != 256)
			{
				throw new ArgumentException("N must be 256 for L = 3072");
			}
			if (this.digest.GetDigestSize() * 8 < this.N)
			{
				throw new InvalidOperationException("Digest output size too small for value of N");
			}
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x0007F110 File Offset: 0x0007E110
		public virtual DsaParameters GenerateParameters()
		{
			if (!this.use186_3)
			{
				return this.GenerateParameters_FIPS186_2();
			}
			return this.GenerateParameters_FIPS186_3();
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x0007F134 File Offset: 0x0007E134
		protected virtual DsaParameters GenerateParameters_FIPS186_2()
		{
			byte[] array = new byte[20];
			byte[] array2 = new byte[20];
			byte[] array3 = new byte[20];
			byte[] array4 = new byte[20];
			int num = (this.L - 1) / 160;
			byte[] array5 = new byte[this.L / 8];
			if (!(this.digest is Sha1Digest))
			{
				throw new InvalidOperationException("can only use SHA-1 for generating FIPS 186-2 parameters");
			}
			BigInteger bigInteger;
			int i;
			BigInteger bigInteger4;
			for (;;)
			{
				this.random.NextBytes(array);
				DsaParametersGenerator.Hash(this.digest, array, array2);
				Array.Copy(array, 0, array3, 0, array.Length);
				DsaParametersGenerator.Inc(array3);
				DsaParametersGenerator.Hash(this.digest, array3, array3);
				for (int num2 = 0; num2 != array4.Length; num2++)
				{
					array4[num2] = array2[num2] ^ array3[num2];
				}
				byte[] array6;
				(array6 = array4)[0] = array6[0] | 128;
				(array6 = array4)[19] = array6[19] | 1;
				bigInteger = new BigInteger(1, array4);
				if (bigInteger.IsProbablePrime(this.certainty))
				{
					byte[] array7 = Arrays.Clone(array);
					DsaParametersGenerator.Inc(array7);
					for (i = 0; i < 4096; i++)
					{
						for (int j = 0; j < num; j++)
						{
							DsaParametersGenerator.Inc(array7);
							DsaParametersGenerator.Hash(this.digest, array7, array2);
							Array.Copy(array2, 0, array5, array5.Length - (j + 1) * array2.Length, array2.Length);
						}
						DsaParametersGenerator.Inc(array7);
						DsaParametersGenerator.Hash(this.digest, array7, array2);
						Array.Copy(array2, array2.Length - (array5.Length - num * array2.Length), array5, 0, array5.Length - num * array2.Length);
						(array6 = array5)[0] = array6[0] | 128;
						BigInteger bigInteger2 = new BigInteger(1, array5);
						BigInteger bigInteger3 = bigInteger2.Mod(bigInteger.ShiftLeft(1));
						bigInteger4 = bigInteger2.Subtract(bigInteger3.Subtract(BigInteger.One));
						if (bigInteger4.BitLength == this.L && bigInteger4.IsProbablePrime(this.certainty))
						{
							goto Block_6;
						}
					}
				}
			}
			Block_6:
			BigInteger bigInteger5 = this.CalculateGenerator_FIPS186_2(bigInteger4, bigInteger, this.random);
			return new DsaParameters(bigInteger4, bigInteger, bigInteger5, new DsaValidationParameters(array, i));
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x0007F358 File Offset: 0x0007E358
		protected virtual BigInteger CalculateGenerator_FIPS186_2(BigInteger p, BigInteger q, SecureRandom r)
		{
			BigInteger bigInteger = p.Subtract(BigInteger.One).Divide(q);
			BigInteger bigInteger2 = p.Subtract(BigInteger.Two);
			BigInteger bigInteger4;
			do
			{
				BigInteger bigInteger3 = BigIntegers.CreateRandomInRange(BigInteger.Two, bigInteger2, r);
				bigInteger4 = bigInteger3.ModPow(bigInteger, p);
			}
			while (bigInteger4.BitLength <= 1);
			return bigInteger4;
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x0007F3A4 File Offset: 0x0007E3A4
		protected virtual DsaParameters GenerateParameters_FIPS186_3()
		{
			IDigest digest = this.digest;
			int num = digest.GetDigestSize() * 8;
			int n = this.N;
			byte[] array = new byte[n / 8];
			int num2 = (this.L - 1) / num;
			int num3 = (this.L - 1) % num;
			byte[] array2 = new byte[digest.GetDigestSize()];
			BigInteger bigInteger2;
			int i;
			BigInteger bigInteger7;
			for (;;)
			{
				this.random.NextBytes(array);
				DsaParametersGenerator.Hash(digest, array, array2);
				BigInteger bigInteger = new BigInteger(1, array2).Mod(BigInteger.One.ShiftLeft(this.N - 1));
				bigInteger2 = bigInteger.SetBit(0).SetBit(this.N - 1);
				if (bigInteger2.IsProbablePrime(this.certainty))
				{
					byte[] array3 = Arrays.Clone(array);
					int num4 = 4 * this.L;
					for (i = 0; i < num4; i++)
					{
						BigInteger bigInteger3 = BigInteger.Zero;
						int j = 0;
						int num5 = 0;
						while (j <= num2)
						{
							DsaParametersGenerator.Inc(array3);
							DsaParametersGenerator.Hash(digest, array3, array2);
							BigInteger bigInteger4 = new BigInteger(1, array2);
							if (j == num2)
							{
								bigInteger4 = bigInteger4.Mod(BigInteger.One.ShiftLeft(num3));
							}
							bigInteger3 = bigInteger3.Add(bigInteger4.ShiftLeft(num5));
							j++;
							num5 += num;
						}
						BigInteger bigInteger5 = bigInteger3.Add(BigInteger.One.ShiftLeft(this.L - 1));
						BigInteger bigInteger6 = bigInteger5.Mod(bigInteger2.ShiftLeft(1));
						bigInteger7 = bigInteger5.Subtract(bigInteger6.Subtract(BigInteger.One));
						if (bigInteger7.BitLength == this.L && bigInteger7.IsProbablePrime(this.certainty))
						{
							goto Block_5;
						}
					}
				}
			}
			Block_5:
			if (this.usageIndex >= 0)
			{
				BigInteger bigInteger8 = this.CalculateGenerator_FIPS186_3_Verifiable(digest, bigInteger7, bigInteger2, array, this.usageIndex);
				if (bigInteger8 != null)
				{
					return new DsaParameters(bigInteger7, bigInteger2, bigInteger8, new DsaValidationParameters(array, i, this.usageIndex));
				}
			}
			BigInteger bigInteger9 = this.CalculateGenerator_FIPS186_3_Unverifiable(bigInteger7, bigInteger2, this.random);
			return new DsaParameters(bigInteger7, bigInteger2, bigInteger9, new DsaValidationParameters(array, i));
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x0007F5A8 File Offset: 0x0007E5A8
		protected virtual BigInteger CalculateGenerator_FIPS186_3_Unverifiable(BigInteger p, BigInteger q, SecureRandom r)
		{
			return this.CalculateGenerator_FIPS186_2(p, q, r);
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x0007F5C0 File Offset: 0x0007E5C0
		protected virtual BigInteger CalculateGenerator_FIPS186_3_Verifiable(IDigest d, BigInteger p, BigInteger q, byte[] seed, int index)
		{
			BigInteger bigInteger = p.Subtract(BigInteger.One).Divide(q);
			byte[] array = Hex.Decode("6767656E");
			byte[] array2 = new byte[seed.Length + array.Length + 1 + 2];
			Array.Copy(seed, 0, array2, 0, seed.Length);
			Array.Copy(array, 0, array2, seed.Length, array.Length);
			array2[array2.Length - 3] = (byte)index;
			byte[] array3 = new byte[d.GetDigestSize()];
			for (int i = 1; i < 65536; i++)
			{
				DsaParametersGenerator.Inc(array2);
				DsaParametersGenerator.Hash(d, array2, array3);
				BigInteger bigInteger2 = new BigInteger(1, array3);
				BigInteger bigInteger3 = bigInteger2.ModPow(bigInteger, p);
				if (bigInteger3.CompareTo(BigInteger.Two) >= 0)
				{
					return bigInteger3;
				}
			}
			return null;
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x0007F678 File Offset: 0x0007E678
		private static bool IsValidDsaStrength(int strength)
		{
			return strength >= 512 && strength <= 1024 && strength % 64 == 0;
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x0007F6A0 File Offset: 0x0007E6A0
		protected static void Hash(IDigest d, byte[] input, byte[] output)
		{
			d.BlockUpdate(input, 0, input.Length);
			d.DoFinal(output, 0);
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x0007F6C4 File Offset: 0x0007E6C4
		private static int GetDefaultN(int L)
		{
			if (L <= 1024)
			{
				return 160;
			}
			return 256;
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x0007F6E4 File Offset: 0x0007E6E4
		protected static void Inc(byte[] buf)
		{
			for (int i = buf.Length - 1; i >= 0; i--)
			{
				byte b = buf[i] + 1;
				buf[i] = b;
				if (b != 0)
				{
					return;
				}
			}
		}

		// Token: 0x04000E2C RID: 3628
		private IDigest digest;

		// Token: 0x04000E2D RID: 3629
		private int L;

		// Token: 0x04000E2E RID: 3630
		private int N;

		// Token: 0x04000E2F RID: 3631
		private int certainty;

		// Token: 0x04000E30 RID: 3632
		private SecureRandom random;

		// Token: 0x04000E31 RID: 3633
		private bool use186_3;

		// Token: 0x04000E32 RID: 3634
		private int usageIndex;
	}
}
