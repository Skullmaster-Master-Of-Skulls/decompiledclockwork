using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Represents the method that will handle <see cref="E:MailBee.SmtpMail.Smtp.TransientErrorOccurred" /> event.
	/// </summary>
	// Token: 0x02000151 RID: 337
	// (Invoke) Token: 0x06000BC1 RID: 3009
	public delegate void SmtpTransientErrorOccurredEventHandler(object sender, SmtpTransientErrorOccurredEventArgs e);
}
