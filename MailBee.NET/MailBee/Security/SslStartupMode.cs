using System;

namespace MailBee.Security
{
	/// <summary>
	/// Specifies in which way the mailer component should switch the connection into TLS/SSL mode.
	/// </summary>
	/// <remarks><b>SslMode</b> property of <see cref="T:MailBee.SmtpMail.SmtpServer" />, <see cref="T:MailBee.Pop3Mail.Pop3" />, or
	/// <see cref="T:MailBee.ImapMail.Imap" /> classes can be used to set any of the values provided by this enumeration.</remarks>
	// Token: 0x02000124 RID: 292
	public enum SslStartupMode
	{
		/// <summary>
		/// The developer must manually call <b>StartTls</b> method of the mailer component
		/// to switch the connection into TLS/SSL mode. However, <see cref="P:MailBee.Global.AutodetectPortAndSslMode" /> property may cause MailBee to automatically
		/// enable TLS/SSL for some well-known hosts or ports even if <see cref="F:MailBee.Security.SslStartupMode.Manual" /> mode is selected.
		/// </summary>
		// Token: 0x04000761 RID: 1889
		Manual,
		/// <summary>
		/// The entire conversation with the mail server will take place under TLS/SSL layer.
		/// To use this mode, the developer should connect to the mail server on dedicated TLS/SSL port
		/// (usually, 465 for SMTP, 995 for POP3, and 993 for IMAP4).
		/// </summary>
		// Token: 0x04000762 RID: 1890
		OnConnect,
		/// <summary>
		/// The mailer component will automatically call <b>StartTls</b> method when appropriate
		/// (prior to login for POP3/IMAP4, prior to hello for SMTP).
		/// No dedicated SSL/TLS port is required (the connection should be made to the regular SMTP, POP3, or IMAP4 port).
		/// Also, some SMTP servers use the special port 587 for StartTLS - the client MUST switch the
		/// connection into secure mode using StartTLS after establishing the connection to port 587. This is different from
		/// connecting to port 25 where the client MAY switch the connection into secure mode (it's up to the client to decide).
		/// StartTLS approach provides the same security level as <see cref="F:MailBee.Security.SslStartupMode.OnConnect" />. However, the mail server must support
		/// STARTTLS (STLS for POP3) extension.
		/// </summary>
		// Token: 0x04000763 RID: 1891
		UseStartTls,
		/// <summary>
		/// Similar to <see cref="F:MailBee.Security.SslStartupMode.UseStartTls" /> but does not require the server support STARTTLS. If the server
		/// supports STARTTLS, MailBee will use it. If STARTTLS is not supported, MailBee will not issue this command
		/// and the entire session will not be SSL-encrypted.
		/// </summary>
		// Token: 0x04000764 RID: 1892
		UseStartTlsIfSupported
	}
}
