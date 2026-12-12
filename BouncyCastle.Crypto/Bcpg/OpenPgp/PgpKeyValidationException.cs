using System;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x0200059A RID: 1434
	[Serializable]
	public class PgpKeyValidationException : PgpException
	{
		// Token: 0x06002CA9 RID: 11433 RVA: 0x000EBAE4 File Offset: 0x000EAAE4
		public PgpKeyValidationException()
		{
		}

		// Token: 0x06002CAA RID: 11434 RVA: 0x000EBAF8 File Offset: 0x000EAAF8
		public PgpKeyValidationException(string message)
			: base(message)
		{
		}

		// Token: 0x06002CAB RID: 11435 RVA: 0x000EBB0C File Offset: 0x000EAB0C
		public PgpKeyValidationException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
