using System;
using System.Security.Cryptography;

namespace Org.BouncyCastle.Crypto.Prng
{
	// Token: 0x020003E1 RID: 993
	public class CryptoApiRandomGenerator : IRandomGenerator
	{
		// Token: 0x06001A7E RID: 6782 RVA: 0x00091068 File Offset: 0x00090068
		public CryptoApiRandomGenerator()
			: this(new RNGCryptoServiceProvider())
		{
		}

		// Token: 0x06001A7F RID: 6783 RVA: 0x00091080 File Offset: 0x00090080
		public CryptoApiRandomGenerator(RandomNumberGenerator rng)
		{
			this.rndProv = rng;
		}

		// Token: 0x06001A80 RID: 6784 RVA: 0x0009109C File Offset: 0x0009009C
		public virtual void AddSeedMaterial(byte[] seed)
		{
		}

		// Token: 0x06001A81 RID: 6785 RVA: 0x000910AC File Offset: 0x000900AC
		public virtual void AddSeedMaterial(long seed)
		{
		}

		// Token: 0x06001A82 RID: 6786 RVA: 0x000910BC File Offset: 0x000900BC
		public virtual void NextBytes(byte[] bytes)
		{
			this.rndProv.GetBytes(bytes);
		}

		// Token: 0x06001A83 RID: 6787 RVA: 0x000910D8 File Offset: 0x000900D8
		public virtual void NextBytes(byte[] bytes, int start, int len)
		{
			if (start < 0)
			{
				throw new ArgumentException("Start offset cannot be negative", "start");
			}
			if (bytes.Length < start + len)
			{
				throw new ArgumentException("Byte array too small for requested offset and length");
			}
			if (bytes.Length == len && start == 0)
			{
				this.NextBytes(bytes);
				return;
			}
			byte[] array = new byte[len];
			this.NextBytes(array);
			Array.Copy(array, 0, bytes, start, len);
		}

		// Token: 0x04001018 RID: 4120
		private readonly RandomNumberGenerator rndProv;
	}
}
