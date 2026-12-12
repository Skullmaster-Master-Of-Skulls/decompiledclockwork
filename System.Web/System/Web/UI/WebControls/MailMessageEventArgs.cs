using System;
using System.Net.Mail;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for e-mail–related events.</summary>
	// Token: 0x02000468 RID: 1128
	public class MailMessageEventArgs : LoginCancelEventArgs
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.UI.WebControls.MailMessageEventArgs" /> class.</summary>
		/// <param name="message">The <see cref="T:System.Net.Mail.MailMessage" /> containing the message.</param>
		// Token: 0x060036DE RID: 14046 RVA: 0x000B1720 File Offset: 0x000AF920
		public MailMessageEventArgs(MailMessage message)
		{
			this._message = message;
		}

		/// <summary>Gets the e-mail message contents.</summary>
		/// <returns>A <see cref="T:System.Web.Mail.MailMessage" /> containing the message contents.</returns>
		// Token: 0x17000FF7 RID: 4087
		// (get) Token: 0x060036DF RID: 14047 RVA: 0x000B172F File Offset: 0x000AF92F
		public MailMessage Message
		{
			get
			{
				return this._message;
			}
		}

		// Token: 0x04002225 RID: 8741
		private MailMessage _message;
	}
}
