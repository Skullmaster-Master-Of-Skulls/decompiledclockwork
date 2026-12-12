using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000498 RID: 1176
	public class TlsFatalAlert : IOException
	{
		// Token: 0x06001F95 RID: 8085 RVA: 0x000A55A8 File Offset: 0x000A45A8
		public TlsFatalAlert(byte alertDescription)
			: this(alertDescription, null)
		{
		}

		// Token: 0x06001F96 RID: 8086 RVA: 0x000A55C0 File Offset: 0x000A45C0
		public TlsFatalAlert(byte alertDescription, Exception alertCause)
			: base(Org.BouncyCastle.Crypto.Tls.AlertDescription.GetText(alertDescription), alertCause)
		{
			this.alertDescription = alertDescription;
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06001F97 RID: 8087 RVA: 0x000A55E4 File Offset: 0x000A45E4
		public virtual byte AlertDescription
		{
			get
			{
				return this.alertDescription;
			}
		}

		// Token: 0x04001445 RID: 5189
		private readonly byte alertDescription;
	}
}
