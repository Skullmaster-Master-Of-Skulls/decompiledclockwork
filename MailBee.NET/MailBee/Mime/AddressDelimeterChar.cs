using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available characters for delimiting e-mail addresses when building an e-mail address string.
	/// <seealso cref="P:MailBee.Mime.MailMessage.Parser" />
	/// </summary>
	/// <remarks>
	/// <para>When building an e-mail address string containing multiple addresses (such as To, CC, BCC fields),
	/// MailBee can delimit individual addresses with either comma or semicolon. This can be set via
	/// <see cref="P:MailBee.Mime.MessageBuilderConfig.AddressDelimeter">MailMessage.Builder.AddressDelimeter</see> property.</para>
	/// <para>Still, it's recommended to leave the default value (comma) since using semicolon violates MIME standard and some mail clients
	/// might not be able to correctly parse messages containing semicolon-delimited e-mail addresses.</para>
	/// <note>When parsing (rather than building) e-mail address string, MailBee recognizes both comma and semicolon as delimiters.</note>
	/// </remarks>
	// Token: 0x02000534 RID: 1332
	public enum AddressDelimeterChar
	{
		/// <summary>
		/// Use comma character (",").
		/// </summary>
		// Token: 0x04001E38 RID: 7736
		Comma,
		/// <summary>
		/// Use semicolon character (";").
		/// </summary>
		// Token: 0x04001E39 RID: 7737
		Semicolon
	}
}
