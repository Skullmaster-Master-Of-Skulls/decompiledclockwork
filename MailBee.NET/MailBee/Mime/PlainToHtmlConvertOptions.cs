using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available flags affecting conversion of the plain-text body into HTML during parsing the message.
	/// <seealso cref="P:MailBee.Mime.MailMessage.Parser" />
	/// </summary>
	/// <remarks>
	/// You can set any combination of these options via <see cref="P:MailBee.Mime.MessageParserConfig.PlainToHtmlOptions">MailMessage.Parser.PlainToHtmlOptions</see> property.
	/// </remarks>
	// Token: 0x02000532 RID: 1330
	[Flags]
	public enum PlainToHtmlConvertOptions
	{
		/// <summary>
		/// No additional options.
		/// </summary>
		// Token: 0x04001E30 RID: 7728
		None = 0,
		/// <summary>
		/// All URIs (URLs) contained in the plain-text body of the message should be converted into HTML links
		/// (e.g. <i>http://www.afterlogic.com</i> will be converted into <i>&lt;a href="http://www.afterlogic.com"&gt;http://www.afterlogic.com&lt;/a&gt;</i> link).
		/// Can be used in conjunction with <see cref="P:MailBee.Mime.MessageParserConfig.AHRefSuffix" /> to further decorate HTML links being produced.
		/// </summary>
		// Token: 0x04001E31 RID: 7729
		UriToLink = 1
	}
}
