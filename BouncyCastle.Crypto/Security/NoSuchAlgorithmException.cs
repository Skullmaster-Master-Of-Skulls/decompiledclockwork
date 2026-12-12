using System;

namespace Org.BouncyCastle.Security
{
	// Token: 0x020005FD RID: 1533
	[Obsolete("Never thrown")]
	[Serializable]
	public class NoSuchAlgorithmException : GeneralSecurityException
	{
		// Token: 0x0600304C RID: 12364 RVA: 0x00104C3C File Offset: 0x00103C3C
		public NoSuchAlgorithmException()
		{
		}

		// Token: 0x0600304D RID: 12365 RVA: 0x00104C50 File Offset: 0x00103C50
		public NoSuchAlgorithmException(string message)
			: base(message)
		{
		}

		// Token: 0x0600304E RID: 12366 RVA: 0x00104C64 File Offset: 0x00103C64
		public NoSuchAlgorithmException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
