using System;
using System.Collections;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x020005D3 RID: 1491
	public abstract class PkixAttrCertChecker
	{
		// Token: 0x06002ECE RID: 11982
		public abstract ISet GetSupportedExtensions();

		// Token: 0x06002ECF RID: 11983
		public abstract void Check(IX509AttributeCertificate attrCert, PkixCertPath certPath, PkixCertPath holderCertPath, ICollection unresolvedCritExts);

		// Token: 0x06002ED0 RID: 11984
		public abstract PkixAttrCertChecker Clone();
	}
}
