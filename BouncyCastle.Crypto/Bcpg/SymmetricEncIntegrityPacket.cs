using System;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000244 RID: 580
	public class SymmetricEncIntegrityPacket : InputStreamPacket
	{
		// Token: 0x06000E44 RID: 3652 RVA: 0x000382F0 File Offset: 0x000372F0
		internal SymmetricEncIntegrityPacket(BcpgInputStream bcpgIn)
			: base(bcpgIn)
		{
			this.version = bcpgIn.ReadByte();
		}

		// Token: 0x040008DB RID: 2267
		internal readonly int version;
	}
}
