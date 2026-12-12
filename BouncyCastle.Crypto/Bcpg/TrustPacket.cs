using System;
using System.IO;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000247 RID: 583
	public class TrustPacket : ContainedPacket
	{
		// Token: 0x06000E4C RID: 3660 RVA: 0x0003844C File Offset: 0x0003744C
		public TrustPacket(BcpgInputStream bcpgIn)
		{
			MemoryStream memoryStream = new MemoryStream();
			int num;
			while ((num = bcpgIn.ReadByte()) >= 0)
			{
				memoryStream.WriteByte((byte)num);
			}
			this.levelAndTrustAmount = memoryStream.ToArray();
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x00038488 File Offset: 0x00037488
		public TrustPacket(int trustCode)
		{
			this.levelAndTrustAmount = new byte[] { (byte)trustCode };
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x000384B0 File Offset: 0x000374B0
		public byte[] GetLevelAndTrustAmount()
		{
			return (byte[])this.levelAndTrustAmount.Clone();
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x000384D0 File Offset: 0x000374D0
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			bcpgOut.WritePacket(PacketTag.Trust, this.levelAndTrustAmount, true);
		}

		// Token: 0x040008EF RID: 2287
		private readonly byte[] levelAndTrustAmount;
	}
}
