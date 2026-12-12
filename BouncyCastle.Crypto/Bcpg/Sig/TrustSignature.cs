using System;

namespace Org.BouncyCastle.Bcpg.Sig
{
	// Token: 0x02000218 RID: 536
	public class TrustSignature : SignatureSubpacket
	{
		// Token: 0x06000D3F RID: 3391 RVA: 0x00033BD0 File Offset: 0x00032BD0
		private static byte[] IntToByteArray(int v1, int v2)
		{
			return new byte[]
			{
				(byte)v1,
				(byte)v2
			};
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x00033BF0 File Offset: 0x00032BF0
		public TrustSignature(bool critical, bool isLongLength, byte[] data)
			: base(SignatureSubpacketTag.TrustSig, critical, isLongLength, data)
		{
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x00033C08 File Offset: 0x00032C08
		public TrustSignature(bool critical, int depth, int trustAmount)
			: base(SignatureSubpacketTag.TrustSig, critical, false, TrustSignature.IntToByteArray(depth, trustAmount))
		{
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x00033C28 File Offset: 0x00032C28
		public int Depth
		{
			get
			{
				return (int)(this.data[0] & byte.MaxValue);
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000D43 RID: 3395 RVA: 0x00033C44 File Offset: 0x00032C44
		public int TrustAmount
		{
			get
			{
				return (int)(this.data[1] & byte.MaxValue);
			}
		}
	}
}
