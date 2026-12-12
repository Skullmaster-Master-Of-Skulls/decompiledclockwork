using System;

namespace Org.BouncyCastle.Bcpg
{
	/// <remarks>Basic type for a symmetric key encrypted packet.</remarks>
	// Token: 0x02000251 RID: 593
	public class SymmetricEncDataPacket : InputStreamPacket
	{
		// Token: 0x060016A9 RID: 5801 RVA: 0x00083546 File Offset: 0x00082546
		public SymmetricEncDataPacket(BcpgInputStream bcpgIn)
			: base(bcpgIn)
		{
		}
	}
}
