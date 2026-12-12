using System;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000221 RID: 545
	public class CompressedDataPacket : InputStreamPacket
	{
		// Token: 0x06000D8D RID: 3469 RVA: 0x00035918 File Offset: 0x00034918
		internal CompressedDataPacket(BcpgInputStream bcpgIn)
			: base(bcpgIn)
		{
			this.algorithm = (CompressionAlgorithmTag)bcpgIn.ReadByte();
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000D8E RID: 3470 RVA: 0x00035938 File Offset: 0x00034938
		public CompressionAlgorithmTag Algorithm
		{
			get
			{
				return this.algorithm;
			}
		}

		// Token: 0x0400082F RID: 2095
		private readonly CompressionAlgorithmTag algorithm;
	}
}
