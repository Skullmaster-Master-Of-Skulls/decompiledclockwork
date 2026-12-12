using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.X509
{
	// Token: 0x0200056E RID: 1390
	public interface IX509Extension
	{
		// Token: 0x06002B91 RID: 11153
		ISet GetCriticalExtensionOids();

		// Token: 0x06002B92 RID: 11154
		ISet GetNonCriticalExtensionOids();

		// Token: 0x06002B93 RID: 11155
		[Obsolete("Use version taking a DerObjectIdentifier instead")]
		Asn1OctetString GetExtensionValue(string oid);

		// Token: 0x06002B94 RID: 11156
		Asn1OctetString GetExtensionValue(DerObjectIdentifier oid);
	}
}
