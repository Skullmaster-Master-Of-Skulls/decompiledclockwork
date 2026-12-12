using System;

namespace System.Net.Configuration
{
	// Token: 0x02000338 RID: 824
	internal sealed class MailSettingsSectionGroupInternal
	{
		// Token: 0x06001D64 RID: 7524 RVA: 0x0008BA92 File Offset: 0x00089C92
		internal MailSettingsSectionGroupInternal()
		{
			this.smtp = SmtpSectionInternal.GetSection();
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06001D65 RID: 7525 RVA: 0x0008BAA5 File Offset: 0x00089CA5
		internal SmtpSectionInternal Smtp
		{
			get
			{
				return this.smtp;
			}
		}

		// Token: 0x06001D66 RID: 7526 RVA: 0x0008BAAD File Offset: 0x00089CAD
		internal static MailSettingsSectionGroupInternal GetSection()
		{
			return new MailSettingsSectionGroupInternal();
		}

		// Token: 0x04001C34 RID: 7220
		private SmtpSectionInternal smtp;
	}
}
