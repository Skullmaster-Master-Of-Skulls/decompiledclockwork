using System;

namespace Org.BouncyCastle.Bcpg.Sig
{
	// Token: 0x02000207 RID: 519
	public class EmbeddedSignature : SignatureSubpacket
	{
		// Token: 0x06000CFD RID: 3325 RVA: 0x00033054 File Offset: 0x00032054
		public EmbeddedSignature(bool critical, bool isLongLength, byte[] data)
			: base(SignatureSubpacketTag.EmbeddedSignature, critical, isLongLength, data)
		{
		}
	}
}
