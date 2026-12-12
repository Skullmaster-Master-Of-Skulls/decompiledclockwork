using System;

namespace Org.BouncyCastle.Asn1.Ntt
{
	/// <summary>From RFC 3657</summary>
	// Token: 0x0200057A RID: 1402
	public abstract class NttObjectIdentifiers
	{
		// Token: 0x040020DA RID: 8410
		public static readonly DerObjectIdentifier IdCamellia128Cbc = new DerObjectIdentifier("1.2.392.200011.61.1.1.1.2");

		// Token: 0x040020DB RID: 8411
		public static readonly DerObjectIdentifier IdCamellia192Cbc = new DerObjectIdentifier("1.2.392.200011.61.1.1.1.3");

		// Token: 0x040020DC RID: 8412
		public static readonly DerObjectIdentifier IdCamellia256Cbc = new DerObjectIdentifier("1.2.392.200011.61.1.1.1.4");

		// Token: 0x040020DD RID: 8413
		public static readonly DerObjectIdentifier IdCamellia128Wrap = new DerObjectIdentifier("1.2.392.200011.61.1.1.3.2");

		// Token: 0x040020DE RID: 8414
		public static readonly DerObjectIdentifier IdCamellia192Wrap = new DerObjectIdentifier("1.2.392.200011.61.1.1.3.3");

		// Token: 0x040020DF RID: 8415
		public static readonly DerObjectIdentifier IdCamellia256Wrap = new DerObjectIdentifier("1.2.392.200011.61.1.1.3.4");
	}
}
