using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Specifies how much of the original message is returned with the delivery status notification
	/// when the message delivery fails.
	/// </summary>
	/// <remarks>If the message delivery succeeds and delivery status notification on succesful
	/// delivery is enabled (i.e. <see cref="F:MailBee.SmtpMail.DsnNotifyCondition.Success" /> bit is set in
	/// <see cref="T:MailBee.SmtpMail.DsnNotifyCondition" />), this value is not used, and only the message header
	/// is returned.</remarks>
	// Token: 0x02000137 RID: 311
	public enum DsnReturnPortion
	{
		/// <summary>
		/// Let the server decide. By default, most servers return only the message header.
		/// </summary>
		// Token: 0x040007CC RID: 1996
		Default,
		/// <summary>
		/// Return only the message header.
		/// </summary>
		// Token: 0x040007CD RID: 1997
		Header,
		/// <summary>
		/// Return the entire message.
		/// </summary>
		// Token: 0x040007CE RID: 1998
		FullMessage
	}
}
