using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Represents the method that will handle <see cref="E:MailBee.SmtpMail.Smtp.MessageDirectSendDone" /> event.
	/// </summary>
	// Token: 0x02000139 RID: 313
	// (Invoke) Token: 0x060009E0 RID: 2528
	public delegate void SmtpMessageDirectSendDoneEventHandler(object sender, SmtpMessageDirectSendDoneEventArgs e);
}
