using System;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x0200058D RID: 1421
	[Serializable]
	public class PgpDataValidationException : PgpException
	{
		// Token: 0x06002C60 RID: 11360 RVA: 0x000EA434 File Offset: 0x000E9434
		public PgpDataValidationException()
		{
		}

		// Token: 0x06002C61 RID: 11361 RVA: 0x000EA448 File Offset: 0x000E9448
		public PgpDataValidationException(string message)
			: base(message)
		{
		}

		// Token: 0x06002C62 RID: 11362 RVA: 0x000EA45C File Offset: 0x000E945C
		public PgpDataValidationException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
