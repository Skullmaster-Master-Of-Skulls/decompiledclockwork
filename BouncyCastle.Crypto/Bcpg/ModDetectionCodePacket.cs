using System;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000232 RID: 562
	public class ModDetectionCodePacket : ContainedPacket
	{
		// Token: 0x06000DDA RID: 3546 RVA: 0x00036430 File Offset: 0x00035430
		internal ModDetectionCodePacket(BcpgInputStream bcpgIn)
		{
			if (bcpgIn == null)
			{
				throw new ArgumentNullException("bcpgIn");
			}
			this.digest = new byte[20];
			bcpgIn.ReadFully(this.digest);
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x0003646C File Offset: 0x0003546C
		public ModDetectionCodePacket(byte[] digest)
		{
			if (digest == null)
			{
				throw new ArgumentNullException("digest");
			}
			this.digest = (byte[])digest.Clone();
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x000364A0 File Offset: 0x000354A0
		public byte[] GetDigest()
		{
			return (byte[])this.digest.Clone();
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x000364C0 File Offset: 0x000354C0
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			bcpgOut.WritePacket(PacketTag.ModificationDetectionCode, this.digest, false);
		}

		// Token: 0x04000859 RID: 2137
		private readonly byte[] digest;
	}
}
