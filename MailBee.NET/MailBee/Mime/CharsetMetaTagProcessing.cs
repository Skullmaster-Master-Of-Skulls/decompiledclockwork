using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available modes which affect processing of <i>META</i> tags
	/// during parsing HTML body of the message.
	/// <seealso cref="P:MailBee.Mime.MailMessage.Parser" />
	/// <seealso cref="P:MailBee.Mime.MessageParserConfig.CharsetMetaTagMode" />
	/// </summary>
	/// <remarks>
	/// <para>If the HTML body of the message contains <i>META</i> tag with charset information, this
	/// may prevent the body from being properly displayed in the client browser if the HTML body content
	/// was converted from the original charset to another charset (for instance, if <i>gb2312</i> (Chinese
	/// Simplified) text has been converted into UTF-8 which is a default response encoding of ASP.NET
	/// web applications). In such cases, it's recommended to tell MailBee to remove <i>META</i> tag containing charset information (<see cref="F:MailBee.Mime.CharsetMetaTagProcessing.RemoveCharsetMetaTag" /> option).</para>
	/// <para>You can set any of these modes via <see cref="P:MailBee.Mime.MessageParserConfig.CharsetMetaTagMode">MailMessage.Parser.CharsetMetaTagMode</see> property.</para>
	/// </remarks>
	// Token: 0x02000538 RID: 1336
	public enum CharsetMetaTagProcessing
	{
		/// <summary>
		/// No modifications.
		/// </summary>
		// Token: 0x04001E48 RID: 7752
		DoNothing,
		/// <summary>
		/// Remove <i>&lt;META content="xxxxxx; charset=xxxxxx"&gt;</i> tag completely.
		/// </summary>
		// Token: 0x04001E49 RID: 7753
		RemoveCharsetMetaTag,
		/// <summary>
		/// Replace the value specified in <i>charset</i> parameter of the <i>&lt;META&gt;</i> tag
		/// with the target charset which will be used to output data to the client (according to <see cref="P:MailBee.Mime.MessageParserConfig.CharsetConverter">MailMessage.Parser.CharsetConverter</see> settings), or
		/// remove this tag completely if the target charset is not specified (the value of
		/// <see cref="T:MailBee.Mime.StringConversionMode">MailMessage.Parser.CharsetConverter.StringConversionConfig.ConversionMode</see> is <see cref="F:MailBee.Mime.StringConversionMode.NoConversion" />).
		/// </summary>
		// Token: 0x04001E4A RID: 7754
		SetCorrectCharset
	}
}
