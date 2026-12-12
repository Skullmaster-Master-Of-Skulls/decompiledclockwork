using System;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x020005DE RID: 1502
	public abstract class PkixCertPathChecker
	{
		// Token: 0x06002F2D RID: 12077
		public abstract void Init(bool forward);

		// Token: 0x06002F2E RID: 12078
		public abstract bool IsForwardCheckingSupported();

		// Token: 0x06002F2F RID: 12079
		public abstract ISet GetSupportedExtensions();

		// Token: 0x06002F30 RID: 12080
		public abstract void Check(X509Certificate cert, ISet unresolvedCritExts);

		// Token: 0x06002F31 RID: 12081 RVA: 0x000F9D40 File Offset: 0x000F8D40
		public virtual object Clone()
		{
			return base.MemberwiseClone();
		}
	}
}
