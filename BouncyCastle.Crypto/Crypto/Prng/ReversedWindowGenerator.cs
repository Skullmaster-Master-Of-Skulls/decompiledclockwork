using System;

namespace Org.BouncyCastle.Crypto.Prng
{
	// Token: 0x020003E5 RID: 997
	public class ReversedWindowGenerator : IRandomGenerator
	{
		// Token: 0x06001A91 RID: 6801 RVA: 0x00091424 File Offset: 0x00090424
		public ReversedWindowGenerator(IRandomGenerator generator, int windowSize)
		{
			if (generator == null)
			{
				throw new ArgumentNullException("generator");
			}
			if (windowSize < 2)
			{
				throw new ArgumentException("Window size must be at least 2", "windowSize");
			}
			this.generator = generator;
			this.window = new byte[windowSize];
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x0009146C File Offset: 0x0009046C
		public virtual void AddSeedMaterial(byte[] seed)
		{
			lock (this)
			{
				this.windowCount = 0;
				this.generator.AddSeedMaterial(seed);
			}
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x000914BC File Offset: 0x000904BC
		public virtual void AddSeedMaterial(long seed)
		{
			lock (this)
			{
				this.windowCount = 0;
				this.generator.AddSeedMaterial(seed);
			}
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x0009150C File Offset: 0x0009050C
		public virtual void NextBytes(byte[] bytes)
		{
			this.doNextBytes(bytes, 0, bytes.Length);
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x00091524 File Offset: 0x00090524
		public virtual void NextBytes(byte[] bytes, int start, int len)
		{
			this.doNextBytes(bytes, start, len);
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x0009153C File Offset: 0x0009053C
		private void doNextBytes(byte[] bytes, int start, int len)
		{
			lock (this)
			{
				int i = 0;
				while (i < len)
				{
					if (this.windowCount < 1)
					{
						this.generator.NextBytes(this.window, 0, this.window.Length);
						this.windowCount = this.window.Length;
					}
					bytes[start + i++] = this.window[--this.windowCount];
				}
			}
		}

		// Token: 0x0400101F RID: 4127
		private readonly IRandomGenerator generator;

		// Token: 0x04001020 RID: 4128
		private byte[] window;

		// Token: 0x04001021 RID: 4129
		private int windowCount;
	}
}
