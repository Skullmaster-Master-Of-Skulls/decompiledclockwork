using System;

namespace Org.BouncyCastle.Ocsp
{
	// Token: 0x02000575 RID: 1397
	[Serializable]
	public class OcspException : Exception
	{
		// Token: 0x06002BCD RID: 11213 RVA: 0x000E67B8 File Offset: 0x000E57B8
		public OcspException()
		{
		}

		// Token: 0x06002BCE RID: 11214 RVA: 0x000E67CC File Offset: 0x000E57CC
		public OcspException(string message)
			: base(message)
		{
		}

		// Token: 0x06002BCF RID: 11215 RVA: 0x000E67E0 File Offset: 0x000E57E0
		public OcspException(string message, Exception e)
			: base(message, e)
		{
		}
	}
}
