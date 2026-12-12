using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001C8 RID: 456
	public interface Asn1TaggedObjectParser : IAsn1Convertible
	{
		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000B69 RID: 2921
		int TagNo { get; }

		// Token: 0x06000B6A RID: 2922
		IAsn1Convertible GetObjectParser(int tag, bool isExplicit);
	}
}
