using System;

namespace System.Net.Configuration
{
	// Token: 0x02000345 RID: 837
	internal sealed class SmtpNetworkElementInternal
	{
		// Token: 0x06001E06 RID: 7686 RVA: 0x0008D2D8 File Offset: 0x0008B4D8
		internal SmtpNetworkElementInternal(SmtpNetworkElement element)
		{
			this.host = element.Host;
			this.port = element.Port;
			this.targetname = element.TargetName;
			this.clientDomain = element.ClientDomain;
			this.enableSsl = element.EnableSsl;
			if (element.DefaultCredentials)
			{
				this.credential = (NetworkCredential)CredentialCache.DefaultCredentials;
				return;
			}
			if (element.UserName != null && element.UserName.Length > 0)
			{
				this.credential = new NetworkCredential(element.UserName, element.Password);
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06001E07 RID: 7687 RVA: 0x0008D36D File Offset: 0x0008B56D
		internal NetworkCredential Credential
		{
			get
			{
				return this.credential;
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06001E08 RID: 7688 RVA: 0x0008D375 File Offset: 0x0008B575
		internal string Host
		{
			get
			{
				return this.host;
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06001E09 RID: 7689 RVA: 0x0008D37D File Offset: 0x0008B57D
		internal string ClientDomain
		{
			get
			{
				return this.clientDomain;
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06001E0A RID: 7690 RVA: 0x0008D385 File Offset: 0x0008B585
		internal int Port
		{
			get
			{
				return this.port;
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06001E0B RID: 7691 RVA: 0x0008D38D File Offset: 0x0008B58D
		internal string TargetName
		{
			get
			{
				return this.targetname;
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06001E0C RID: 7692 RVA: 0x0008D395 File Offset: 0x0008B595
		internal bool EnableSsl
		{
			get
			{
				return this.enableSsl;
			}
		}

		// Token: 0x04001C90 RID: 7312
		private string targetname;

		// Token: 0x04001C91 RID: 7313
		private string host;

		// Token: 0x04001C92 RID: 7314
		private string clientDomain;

		// Token: 0x04001C93 RID: 7315
		private int port;

		// Token: 0x04001C94 RID: 7316
		private NetworkCredential credential;

		// Token: 0x04001C95 RID: 7317
		private bool enableSsl;
	}
}
