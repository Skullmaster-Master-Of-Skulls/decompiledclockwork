using System;

namespace Org.BouncyCastle.Security.Certificates
{
	// Token: 0x020005EF RID: 1519
	[Serializable]
	public class CrlException : GeneralSecurityException
	{
		// Token: 0x06002FFA RID: 12282 RVA: 0x00101610 File Offset: 0x00100610
		public CrlException()
		{
		}

		// Token: 0x06002FFB RID: 12283 RVA: 0x00101624 File Offset: 0x00100624
		public CrlException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06002FFC RID: 12284 RVA: 0x00101638 File Offset: 0x00100638
		public CrlException(string msg, Exception e)
			: base(msg, e)
		{
		}
	}
}
