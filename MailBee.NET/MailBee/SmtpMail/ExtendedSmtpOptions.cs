using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Provides flags specifying which ESMTP extensions will be enabled during SMTP session.
	/// <seealso cref="P:MailBee.SmtpMail.SmtpServer.Pipelining" />
	/// <seealso cref="P:MailBee.Global.SafeMode" />
	/// </summary>
	/// <remarks>
	/// <para>Even if ESMTP extensions are enabled, MailBee will use only those extensions
	/// which are supported by a particular ESMTP server. The flags provided by this enumeration
	/// should be used if the developer wishes to disable certain ESMTP extensions even if they
	/// are supported by the server.</para>
	/// <para>8BITMIME/BINARYMIME ESMTP extensions are disabled by default and cannot be enabled via
	/// this enumeration's flags. This is because 8BITMIME/BINARYMIME, when used, cause problems
	/// with delivery of e-mail messages via multiple SMTP servers in chain. This happens when
	/// MailBee submits a message to 8BITMIME/BINARYMIME-enabled SMTP relay server and that
	/// server then attempts to relay the message to the end recipient's SMTP server and
	/// that destination SMTP server does not support 8BITMIME/BINARYMIME.</para>
	/// <para>To enable 8BITMIME/BINARYMIME (if it's required for some reason), set <see cref="P:MailBee.SmtpMail.Smtp.Conversion8BitTo7bit" /> property to non-default value.</para>
	/// <note>ESMTP PIPELINING extension can be disabled by setting <see cref="P:MailBee.SmtpMail.SmtpServer.Pipelining">SmtpServer.Pipelining</see>
	/// property value to <b>false</b>. Or, for direct send mode (via DNS MX lookup), the property to set is
	/// <see cref="P:MailBee.SmtpMail.DirectSendServerConfig.SmtpOptions">Smtp.DirectSendDefaults.SmtpOptions</see>.</note>
	/// <para>To disable all extended features (except AUTH) and achieve maximum compatibility level, set <see cref="P:MailBee.Global.SafeMode">Global.SafeMode</see>
	/// to <b>true</b> prior to creating any instances of MailBee classes or calling their methods.</para>
	/// </remarks>
	// Token: 0x02000163 RID: 355
	[Flags]
	public enum ExtendedSmtpOptions
	{
		/// <summary>
		/// CHUNKING, DSN, SIZE, and AUTH extensions are enabled.
		/// </summary>
		// Token: 0x0400088E RID: 2190
		Default = 0,
		/// <summary>
		/// Disable CHUNKING extension (RFC1830.3). Sending large messages will be less efficient. However,
		/// some servers work slowly or don't work at all when CHUNKING is used (even though they advertize CHUNKING in the list
		/// of supported extensions). For instance, disabling CHUNKING may help with MS Exchange servers which have SMTP Tar Pitting enabled.
		/// </summary>
		// Token: 0x0400088F RID: 2191
		NoChunking = 1,
		/// <summary>
		/// Disable Delivery Status Notification extension (RFC1891). <see cref="P:MailBee.SmtpMail.Smtp.DeliveryNotification" />
		/// settings will be ignored.
		/// </summary>
		// Token: 0x04000890 RID: 2192
		NoDsn = 2,
		/// <summary>
		/// Disable SIZE extension (RFC1870). Exceeding maximum allowed message size will
		/// not be detected until the message data is completely sent to the server.
		/// </summary>
		// Token: 0x04000891 RID: 2193
		NoSize = 4,
		/// <summary>
		/// Completely disable ESMTP and send HELO command instead of EHLO as initial greeting.
		/// No ESMTP extensions (including PIPELINING) will be available. <see cref="M:MailBee.SmtpMail.Smtp.GetExtensions" /> method
		/// will return a null reference (<b>Nothing</b> in Visual Basic). ESMTP authentication will not work
		/// (POP-before-SMTP authentication will still work if it's supported by the server).
		/// </summary>
		// Token: 0x04000892 RID: 2194
		ClassicSmtpMode = 8
	}
}
