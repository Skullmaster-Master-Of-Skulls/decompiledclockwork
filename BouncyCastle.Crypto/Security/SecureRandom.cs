using System;
using System.Threading;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Prng;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Security
{
	// Token: 0x020003E6 RID: 998
	public class SecureRandom : Random
	{
		// Token: 0x06001A97 RID: 6807 RVA: 0x000915D0 File Offset: 0x000905D0
		private static long NextCounterValue()
		{
			return Interlocked.Increment(ref SecureRandom.counter);
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06001A98 RID: 6808 RVA: 0x000915E8 File Offset: 0x000905E8
		private static SecureRandom Master
		{
			get
			{
				return SecureRandom.master;
			}
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x000915FC File Offset: 0x000905FC
		private static DigestRandomGenerator CreatePrng(string digestName, bool autoSeed)
		{
			IDigest digest = DigestUtilities.GetDigest(digestName);
			if (digest == null)
			{
				return null;
			}
			DigestRandomGenerator digestRandomGenerator = new DigestRandomGenerator(digest);
			if (autoSeed)
			{
				digestRandomGenerator.AddSeedMaterial(SecureRandom.NextCounterValue());
				digestRandomGenerator.AddSeedMaterial(SecureRandom.GetNextBytes(SecureRandom.Master, digest.GetDigestSize()));
			}
			return digestRandomGenerator;
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x00091644 File Offset: 0x00090644
		public static byte[] GetNextBytes(SecureRandom secureRandom, int length)
		{
			byte[] array = new byte[length];
			secureRandom.NextBytes(array);
			return array;
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x00091660 File Offset: 0x00090660
		public static SecureRandom GetInstance(string algorithm)
		{
			return SecureRandom.GetInstance(algorithm, true);
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x00091674 File Offset: 0x00090674
		public static SecureRandom GetInstance(string algorithm, bool autoSeed)
		{
			string text = Platform.ToUpperInvariant(algorithm);
			if (Platform.EndsWith(text, "PRNG"))
			{
				string text2 = text.Substring(0, text.Length - "PRNG".Length);
				DigestRandomGenerator digestRandomGenerator = SecureRandom.CreatePrng(text2, autoSeed);
				if (digestRandomGenerator != null)
				{
					return new SecureRandom(digestRandomGenerator);
				}
			}
			throw new ArgumentException("Unrecognised PRNG algorithm: " + algorithm, "algorithm");
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x000916D8 File Offset: 0x000906D8
		[Obsolete("Call GenerateSeed() on a SecureRandom instance instead")]
		public static byte[] GetSeed(int length)
		{
			return SecureRandom.GetNextBytes(SecureRandom.Master, length);
		}

		// Token: 0x06001A9E RID: 6814 RVA: 0x000916F0 File Offset: 0x000906F0
		public SecureRandom()
			: this(SecureRandom.CreatePrng("SHA256", true))
		{
		}

		// Token: 0x06001A9F RID: 6815 RVA: 0x00091710 File Offset: 0x00090710
		[Obsolete("Use GetInstance/SetSeed instead")]
		public SecureRandom(byte[] seed)
			: this(SecureRandom.CreatePrng("SHA1", false))
		{
			this.SetSeed(seed);
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x00091738 File Offset: 0x00090738
		public SecureRandom(IRandomGenerator generator)
			: base(0)
		{
			this.generator = generator;
		}

		// Token: 0x06001AA1 RID: 6817 RVA: 0x00091754 File Offset: 0x00090754
		public virtual byte[] GenerateSeed(int length)
		{
			return SecureRandom.GetNextBytes(SecureRandom.Master, length);
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x0009176C File Offset: 0x0009076C
		public virtual void SetSeed(byte[] seed)
		{
			this.generator.AddSeedMaterial(seed);
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x00091788 File Offset: 0x00090788
		public virtual void SetSeed(long seed)
		{
			this.generator.AddSeedMaterial(seed);
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x000917A4 File Offset: 0x000907A4
		public override int Next()
		{
			return this.NextInt() & int.MaxValue;
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x000917C0 File Offset: 0x000907C0
		public override int Next(int maxValue)
		{
			if (maxValue < 2)
			{
				if (maxValue < 0)
				{
					throw new ArgumentOutOfRangeException("maxValue", "cannot be negative");
				}
				return 0;
			}
			else
			{
				if ((maxValue & (maxValue - 1)) == 0)
				{
					return this.NextInt() & (maxValue - 1);
				}
				int num;
				int num2;
				do
				{
					num = this.NextInt() & int.MaxValue;
					num2 = num % maxValue;
				}
				while (num - num2 + (maxValue - 1) < 0);
				return num2;
			}
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x00091818 File Offset: 0x00090818
		public override int Next(int minValue, int maxValue)
		{
			if (maxValue <= minValue)
			{
				if (maxValue == minValue)
				{
					return minValue;
				}
				throw new ArgumentException("maxValue cannot be less than minValue");
			}
			else
			{
				int num = maxValue - minValue;
				if (num > 0)
				{
					return minValue + this.Next(num);
				}
				int num2;
				do
				{
					num2 = this.NextInt();
				}
				while (num2 < minValue || num2 >= maxValue);
				return num2;
			}
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x0009185C File Offset: 0x0009085C
		public override void NextBytes(byte[] buf)
		{
			this.generator.NextBytes(buf);
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x00091878 File Offset: 0x00090878
		public virtual void NextBytes(byte[] buf, int off, int len)
		{
			this.generator.NextBytes(buf, off, len);
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x00091894 File Offset: 0x00090894
		public override double NextDouble()
		{
			return Convert.ToDouble((ulong)this.NextLong()) / SecureRandom.DoubleScale;
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x000918B4 File Offset: 0x000908B4
		public virtual int NextInt()
		{
			byte[] array = new byte[4];
			this.NextBytes(array);
			uint num = (uint)array[0];
			num <<= 8;
			num |= (uint)array[1];
			num <<= 8;
			num |= (uint)array[2];
			num <<= 8;
			return (int)(num | (uint)array[3]);
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x000918F4 File Offset: 0x000908F4
		public virtual long NextLong()
		{
			return (long)(((ulong)this.NextInt() << 32) | (ulong)this.NextInt());
		}

		// Token: 0x04001022 RID: 4130
		private static long counter = Times.NanoTime();

		// Token: 0x04001023 RID: 4131
		private static readonly SecureRandom master = new SecureRandom(new CryptoApiRandomGenerator());

		// Token: 0x04001024 RID: 4132
		protected readonly IRandomGenerator generator;

		// Token: 0x04001025 RID: 4133
		private static readonly double DoubleScale = Math.Pow(2.0, 64.0);
	}
}
