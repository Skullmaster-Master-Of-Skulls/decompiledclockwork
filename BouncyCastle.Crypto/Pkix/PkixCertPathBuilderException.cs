using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x020005DB RID: 1499
	[Serializable]
	public class PkixCertPathBuilderException : GeneralSecurityException
	{
		// Token: 0x06002F20 RID: 12064 RVA: 0x000F9AF0 File Offset: 0x000F8AF0
		public PkixCertPathBuilderException()
		{
		}

		// Token: 0x06002F21 RID: 12065 RVA: 0x000F9B04 File Offset: 0x000F8B04
		public PkixCertPathBuilderException(string message)
			: base(message)
		{
		}

		// Token: 0x06002F22 RID: 12066 RVA: 0x000F9B18 File Offset: 0x000F8B18
		public PkixCertPathBuilderException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
