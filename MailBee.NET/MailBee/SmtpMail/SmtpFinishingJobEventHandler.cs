using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Represents the method that will handle <see cref="E:MailBee.SmtpMail.Smtp.FinishingJob" /> event.
	/// </summary>
	// Token: 0x02000155 RID: 341
	// (Invoke) Token: 0x06000BE7 RID: 3047
	public delegate void SmtpFinishingJobEventHandler(object sender, SmtpFinishingJobEventArgs e);
}
