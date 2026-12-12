using System;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x0200023F RID: 575
	public class SecretSubkeyPacket : SecretKeyPacket
	{
		// Token: 0x06000E29 RID: 3625 RVA: 0x00037604 File Offset: 0x00036604
		internal SecretSubkeyPacket(BcpgInputStream bcpgIn)
			: base(bcpgIn)
		{
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x00037618 File Offset: 0x00036618
		public SecretSubkeyPacket(PublicKeyPacket pubKeyPacket, SymmetricKeyAlgorithmTag encAlgorithm, S2k s2k, byte[] iv, byte[] secKeyData)
			: base(pubKeyPacket, encAlgorithm, s2k, iv, secKeyData)
		{
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x00037634 File Offset: 0x00036634
		public SecretSubkeyPacket(PublicKeyPacket pubKeyPacket, SymmetricKeyAlgorithmTag encAlgorithm, int s2kUsage, S2k s2k, byte[] iv, byte[] secKeyData)
			: base(pubKeyPacket, encAlgorithm, s2kUsage, s2k, iv, secKeyData)
		{
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x00037650 File Offset: 0x00036650
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			bcpgOut.WritePacket(PacketTag.SecretSubkey, base.GetEncodedContents(), true);
		}
	}
}
