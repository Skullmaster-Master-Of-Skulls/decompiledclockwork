using System;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x0200058C RID: 1420
	[Serializable]
	public class PgpException : Exception
	{
		// Token: 0x06002C5C RID: 11356 RVA: 0x000EA3E0 File Offset: 0x000E93E0
		public PgpException()
		{
		}

		// Token: 0x06002C5D RID: 11357 RVA: 0x000EA3F4 File Offset: 0x000E93F4
		public PgpException(string message)
			: base(message)
		{
		}

		// Token: 0x06002C5E RID: 11358 RVA: 0x000EA408 File Offset: 0x000E9408
		public PgpException(string message, Exception exception)
			: base(message, exception)
		{
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06002C5F RID: 11359 RVA: 0x000EA420 File Offset: 0x000E9420
		[Obsolete("Use InnerException property")]
		public Exception UnderlyingException
		{
			get
			{
				return base.InnerException;
			}
		}
	}
}
