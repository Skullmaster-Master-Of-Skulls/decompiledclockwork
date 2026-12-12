using System;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x0200022E RID: 558
	public class ExperimentalPacket : ContainedPacket
	{
		// Token: 0x06000DCF RID: 3535 RVA: 0x00036280 File Offset: 0x00035280
		internal ExperimentalPacket(PacketTag tag, BcpgInputStream bcpgIn)
		{
			this.tag = tag;
			this.contents = bcpgIn.ReadAll();
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000DD0 RID: 3536 RVA: 0x000362A8 File Offset: 0x000352A8
		public PacketTag Tag
		{
			get
			{
				return this.tag;
			}
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x000362BC File Offset: 0x000352BC
		public byte[] GetContents()
		{
			return (byte[])this.contents.Clone();
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x000362DC File Offset: 0x000352DC
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			bcpgOut.WritePacket(this.tag, this.contents, true);
		}

		// Token: 0x04000847 RID: 2119
		private readonly PacketTag tag;

		// Token: 0x04000848 RID: 2120
		private readonly byte[] contents;
	}
}
