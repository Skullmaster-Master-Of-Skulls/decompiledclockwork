using System;

namespace Org.BouncyCastle.Security
{
	// Token: 0x02000603 RID: 1539
	[Serializable]
	public class SignatureException : GeneralSecurityException
	{
		// Token: 0x06003089 RID: 12425 RVA: 0x00107700 File Offset: 0x00106700
		public SignatureException()
		{
		}

		// Token: 0x0600308A RID: 12426 RVA: 0x00107714 File Offset: 0x00106714
		public SignatureException(string message)
			: base(message)
		{
		}

		// Token: 0x0600308B RID: 12427 RVA: 0x00107728 File Offset: 0x00106728
		public SignatureException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
