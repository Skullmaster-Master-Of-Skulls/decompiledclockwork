using System;
using Org.BouncyCastle.Crypto.Utilities;

namespace Org.BouncyCastle.Crypto.Prng
{
	// Token: 0x020003E2 RID: 994
	public class DigestRandomGenerator : IRandomGenerator
	{
		// Token: 0x06001A84 RID: 6788 RVA: 0x00091138 File Offset: 0x00090138
		public DigestRandomGenerator(IDigest digest)
		{
			this.digest = digest;
			this.seed = new byte[digest.GetDigestSize()];
			this.seedCounter = 1L;
			this.state = new byte[digest.GetDigestSize()];
			this.stateCounter = 1L;
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x00091184 File Offset: 0x00090184
		public void AddSeedMaterial(byte[] inSeed)
		{
			lock (this)
			{
				this.DigestUpdate(inSeed);
				this.DigestUpdate(this.seed);
				this.DigestDoFinal(this.seed);
			}
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x000911E0 File Offset: 0x000901E0
		public void AddSeedMaterial(long rSeed)
		{
			lock (this)
			{
				this.DigestAddCounter(rSeed);
				this.DigestUpdate(this.seed);
				this.DigestDoFinal(this.seed);
			}
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x0009123C File Offset: 0x0009023C
		public void NextBytes(byte[] bytes)
		{
			this.NextBytes(bytes, 0, bytes.Length);
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x00091254 File Offset: 0x00090254
		public void NextBytes(byte[] bytes, int start, int len)
		{
			lock (this)
			{
				int num = 0;
				this.GenerateState();
				int num2 = start + len;
				for (int i = start; i < num2; i++)
				{
					if (num == this.state.Length)
					{
						this.GenerateState();
						num = 0;
					}
					bytes[i] = this.state[num++];
				}
			}
		}

		// Token: 0x06001A89 RID: 6793 RVA: 0x000912C8 File Offset: 0x000902C8
		private void CycleSeed()
		{
			this.DigestUpdate(this.seed);
			long num;
			this.seedCounter = (num = this.seedCounter) + 1L;
			this.DigestAddCounter(num);
			this.DigestDoFinal(this.seed);
		}

		// Token: 0x06001A8A RID: 6794 RVA: 0x00091308 File Offset: 0x00090308
		private void GenerateState()
		{
			long num;
			this.stateCounter = (num = this.stateCounter) + 1L;
			this.DigestAddCounter(num);
			this.DigestUpdate(this.state);
			this.DigestUpdate(this.seed);
			this.DigestDoFinal(this.state);
			if (this.stateCounter % 10L == 0L)
			{
				this.CycleSeed();
			}
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x00091368 File Offset: 0x00090368
		private void DigestAddCounter(long seedVal)
		{
			byte[] array = new byte[8];
			Pack.UInt64_To_LE((ulong)seedVal, array);
			this.digest.BlockUpdate(array, 0, array.Length);
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x00091394 File Offset: 0x00090394
		private void DigestUpdate(byte[] inSeed)
		{
			this.digest.BlockUpdate(inSeed, 0, inSeed.Length);
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x000913B4 File Offset: 0x000903B4
		private void DigestDoFinal(byte[] result)
		{
			this.digest.DoFinal(result, 0);
		}

		// Token: 0x04001019 RID: 4121
		private const long CYCLE_COUNT = 10L;

		// Token: 0x0400101A RID: 4122
		private long stateCounter;

		// Token: 0x0400101B RID: 4123
		private long seedCounter;

		// Token: 0x0400101C RID: 4124
		private IDigest digest;

		// Token: 0x0400101D RID: 4125
		private byte[] state;

		// Token: 0x0400101E RID: 4126
		private byte[] seed;
	}
}
