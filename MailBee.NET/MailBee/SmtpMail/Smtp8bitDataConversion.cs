using System;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Defines the available actions to perform when the message contains 8bit data when
	/// the SMTP server does not support transmission of 8bit data.
	/// <seealso cref="P:MailBee.SmtpMail.Smtp.Conversion8BitTo7bit" />
	/// </summary>
	/// <remarks>
	/// <para>The developer can set this action via <see cref="P:MailBee.SmtpMail.Smtp.Conversion8BitTo7bit" /> property.</para>
	/// <para>All modes other than <see cref="F:MailBee.SmtpMail.Smtp8bitDataConversion.DoNothing" /> will either take advantage of
	/// 8BITMIME (RFC1426) and BINARYMIME (RFC1830.4) extensions (so that no 8bit-to-7bit conversion will be made)
	/// or do 8bit-to-7bit conversion (or throw exceptions, raise warning events, etc) if the SMTP server does not support these extensions
	/// or MailBee was configured to operate in classic SMTP mode with all ESMTP extensions disabled
	/// (see <see cref="P:MailBee.SmtpMail.SmtpServer.SmtpOptions" /> for details).</para>
	/// </remarks>
	// Token: 0x02000164 RID: 356
	public enum Smtp8bitDataConversion
	{
		/// <summary>
		/// Do not care about 8bit-to-7bit conversion. The fastest setting.
		/// </summary>
		// Token: 0x04000894 RID: 2196
		DoNothing,
		/// <summary>
		/// Check if the SMTP server supports 8BITMIME/BINARYMIME extensions.
		/// If they are supported, no conversion will be made. If they are not supported,
		/// convert the data into 7bit and raise <see cref="E:MailBee.SmtpMail.Smtp.ErrorOccurred" /> warning event
		/// passing <see cref="T:MailBee.SmtpMail.MailBeeSmtp8bitDataNotSupportedException" /> as
		/// <see cref="P:MailBee.ErrorEventArgs.Reason" /> parameter value, and also put the
		/// corresponding message into the log if logging is enabled.
		/// </summary>
		// Token: 0x04000895 RID: 2197
		ConvertAndWarn,
		/// <summary>
		/// Check 8BITMIME/BINARYMIME availibility and silently convert the data into 7bit
		/// if 8BITMIME/BINARYMIME not supported.
		/// </summary>
		// Token: 0x04000896 RID: 2198
		ConvertAndForget,
		/// <summary>
		/// Check 8BITMIME/BINARYMIME availibility and, if they are not supported,
		/// raise <see cref="E:MailBee.SmtpMail.Smtp.ErrorOccurred" /> warning event
		/// passing <see cref="T:MailBee.SmtpMail.MailBeeSmtp8bitDataNotSupportedException" /> as
		/// <see cref="P:MailBee.ErrorEventArgs.Reason" /> parameter value, and also put the
		/// corresponding message into the log if logging is enabled.
		/// </summary>
		// Token: 0x04000897 RID: 2199
		WarnOnly,
		/// <summary>
		/// Check 8BITMIME/BINARYMIME availibility and, if they are not supported,
		/// throw <see cref="T:MailBee.SmtpMail.MailBeeSmtp8bitDataNotSupportedException" />.
		/// </summary>
		// Token: 0x04000898 RID: 2200
		ThrowException
	}
}
