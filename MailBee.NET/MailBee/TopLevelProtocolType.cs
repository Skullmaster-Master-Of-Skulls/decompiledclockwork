using System;

namespace MailBee
{
	/// <summary>
	/// Defines types of MailBee main protocols.
	/// </summary>
	/// <remarks>
	/// <para>This enumeration is mainly used as the type of <b>Protocol</b> property
	/// of many network-specific exceptions and events
	/// (such as <see cref="P:MailBee.ConnectedEventArgs.Protocol">ConnectedEventArgs.Protocol</see>).</para>
	/// <para>The value of such a property indicates the context in which
	/// the corresponding exception or event has occurred. This provides the developer with
	/// additional information on the exception or event.</para>
	/// <para>For instance, the developer implementing sending mail via <see cref="T:MailBee.SmtpMail.Smtp" />
	/// component can read this property in the exception handler in order to determine whether
	/// the exception was caused by SMTP connection error or by DNS/MX error (or even by POP3 error
	/// during POP-before-SMTP authentication).</para>
	/// </remarks>
	// Token: 0x02000037 RID: 55
	public enum TopLevelProtocolType
	{
		/// <summary>
		/// The current context is unknown.
		/// </summary>
		// Token: 0x04000153 RID: 339
		Unknown,
		/// <summary>
		/// The current context is DNS.
		/// </summary>
		// Token: 0x04000154 RID: 340
		Dns,
		/// <summary>
		/// The current context is SMTP.
		/// </summary>
		// Token: 0x04000155 RID: 341
		Smtp,
		/// <summary>
		/// The current context is POP3.
		/// </summary>
		// Token: 0x04000156 RID: 342
		Pop3,
		/// <summary>
		/// The current context is IMAP.
		/// </summary>
		// Token: 0x04000157 RID: 343
		Imap,
		/// <summary>
		/// The current context is EWS (Exchange Web Services).
		/// </summary>
		// Token: 0x04000158 RID: 344
		Ews
	}
}
