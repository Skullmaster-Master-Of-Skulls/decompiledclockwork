using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003D4 RID: 980
	public class TweakableBlockCipherParameters : ICipherParameters
	{
		// Token: 0x06001A39 RID: 6713 RVA: 0x0008FA44 File Offset: 0x0008EA44
		public TweakableBlockCipherParameters(KeyParameter key, byte[] tweak)
		{
			this.key = key;
			this.tweak = Arrays.Clone(tweak);
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06001A3A RID: 6714 RVA: 0x0008FA6C File Offset: 0x0008EA6C
		public KeyParameter Key
		{
			get
			{
				return this.key;
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06001A3B RID: 6715 RVA: 0x0008FA80 File Offset: 0x0008EA80
		public byte[] Tweak
		{
			get
			{
				return this.tweak;
			}
		}

		// Token: 0x04000FEA RID: 4074
		private readonly byte[] tweak;

		// Token: 0x04000FEB RID: 4075
		private readonly KeyParameter key;
	}
}
