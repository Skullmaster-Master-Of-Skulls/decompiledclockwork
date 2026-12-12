using System;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x0200023A RID: 570
	public class PublicSubkeyPacket : PublicKeyPacket
	{
		// Token: 0x06000DFD RID: 3581 RVA: 0x00036CE8 File Offset: 0x00035CE8
		internal PublicSubkeyPacket(BcpgInputStream bcpgIn)
			: base(bcpgIn)
		{
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x00036CFC File Offset: 0x00035CFC
		public PublicSubkeyPacket(PublicKeyAlgorithmTag algorithm, DateTime time, IBcpgKey key)
			: base(algorithm, time, key)
		{
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x00036D14 File Offset: 0x00035D14
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			bcpgOut.WritePacket(PacketTag.PublicSubkey, this.GetEncodedContents(), true);
		}
	}
}
