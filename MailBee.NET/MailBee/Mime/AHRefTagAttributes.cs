using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available attributes of <i>&lt;A HREF&gt;</i> tags contained in HTML message body
	/// which can be affected by cleanup process during parsing the message.
	/// <seealso cref="P:MailBee.Mime.MailMessage.Parser" />
	/// <seealso cref="P:MailBee.Mime.MessageParserConfig.AHRefCleanup" />
	/// <seealso cref="P:MailBee.Mime.MessageParserConfig.AHRefSuffix" />
	/// </summary>
	/// <remarks>
	/// <para>
	/// In order to display an HTML body of a message in the browser, it's a common practice
	/// to process links in a certain way. For instance, the developer may wish to apply specific styles or attributes
	/// to each <i>&lt;A HREF&gt;</i> tag (such as add <i>target=_blank</i> attribute to make links open in a new window).
	/// The existing attributes need to be deleted in this case (otherwise, they would interfere with the new ones).
	/// </para>
	/// <para>
	/// To specify which attributes of <i>&lt;A HREF&gt;</i> tags must be deleted during parsing the message,
	/// the developer should set <see cref="P:MailBee.Mime.MessageParserConfig.AHRefCleanup">MailMessage.Parser.AHRefCleanup</see> property.
	/// </para>
	/// <para>To specify which attributes need to be added to <i>&lt;A HREF&gt;</i> tags, the developer
	/// should set <see cref="P:MailBee.Mime.MessageParserConfig.AHRefSuffix">MailMessage.Parser.AHRefSuffix</see> property.
	/// </para>
	/// <note>More advanced processing of HTML documents is supported by <see cref="N:MailBee.Html" /> classes.</note>
	/// </remarks>
	// Token: 0x0200053A RID: 1338
	[Flags]
	public enum AHRefTagAttributes
	{
		/// <summary>
		/// No attributes will be affected.
		/// </summary>
		// Token: 0x04001E51 RID: 7761
		None = 0,
		/// <summary>
		/// The <i>target</i> attribute will be affected.
		/// </summary>
		// Token: 0x04001E52 RID: 7762
		Target = 1,
		/// <summary>
		/// The <i>class</i> and <i>style</i> attributes will be affected.
		/// </summary>
		// Token: 0x04001E53 RID: 7763
		ClassAndStyle = 2,
		/// <summary>
		/// The <i>onclick</i> attribute will be affected.
		/// </summary>
		// Token: 0x04001E54 RID: 7764
		Onclick = 4
	}
}
