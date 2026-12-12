using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Specifies events that trigger ESMTP server to send delivery status notification
	/// back to the sender of the message.
	/// </summary>
	/// <remarks>
	/// <para>If the SMTP server the message it submitted to supports ESMTP DSN (Delivery Status
	/// Notification) extension, it's possible to tell the server to send notifications
	/// on message delivery (successful, failed, or both) to the message sender.</para>
	/// <para>If the SMTP server does not support ESMTP DSN, this value is ignored.</para>
	/// </remarks>
	// Token: 0x02000136 RID: 310
	[Flags]
	public enum DsnNotifyCondition
	{
		/// <summary>
		/// Send notificaton at the server discretion. Usually, this is equivalent to either
		/// <see cref="F:MailBee.SmtpMail.DsnNotifyCondition.Failure" /> or bitwise combination of <see cref="F:MailBee.SmtpMail.DsnNotifyCondition.Failure" /> and
		/// <see cref="F:MailBee.SmtpMail.DsnNotifyCondition.Delay" />.
		/// </summary>
		// Token: 0x040007C5 RID: 1989
		Default = 0,
		/// <summary>
		/// Notify if message delivery fails.
		/// </summary>
		// Token: 0x040007C6 RID: 1990
		Failure = 1,
		/// <summary>
		/// Notify if message delivery is delayed.
		/// </summary>
		// Token: 0x040007C7 RID: 1991
		Delay = 2,
		/// <summary>
		/// Notify if the message delivery succeeds.
		/// </summary>
		// Token: 0x040007C8 RID: 1992
		Success = 4,
		/// <summary>
		/// Notify always. This value is a bitwise combination of <see cref="F:MailBee.SmtpMail.DsnNotifyCondition.Failure" />,
		/// <see cref="F:MailBee.SmtpMail.DsnNotifyCondition.Delay" />, and <see cref="F:MailBee.SmtpMail.DsnNotifyCondition.Success" />.
		/// </summary>
		// Token: 0x040007C9 RID: 1993
		Always = 7,
		/// <summary>
		/// Do not send notification under any circumstances.
		/// </summary>
		// Token: 0x040007CA RID: 1994
		Never = 8
	}
}
