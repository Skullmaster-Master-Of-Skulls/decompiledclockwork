using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available flags which affect how HTML body of a message should be converted into simple HTML.
	/// <seealso cref="P:MailBee.Mime.MailMessage.Parser" />
	/// <seealso cref="P:MailBee.Mime.MessageParserConfig.HtmlToSimpleHtmlMode" />
	/// <seealso cref="P:MailBee.Mime.MessageParserConfig.HtmlToSimpleHtmlOptions" />
	/// </summary>
	/// <remarks>
	/// You can set any combination of these options via <see cref="P:MailBee.Mime.MessageParserConfig.HtmlToSimpleHtmlOptions">MailMessage.Parser.HtmlToSimpleHtmlOptions</see> property.
	/// </remarks>
	// Token: 0x02000533 RID: 1331
	[Flags]
	public enum HtmlToSimpleHtmlConvertOptions
	{
		/// <summary>
		/// No extra processing.
		/// </summary>
		// Token: 0x04001E33 RID: 7731
		None = 0,
		/// <summary>
		/// The alternative text (contents of <i>ALT</i> element of <i>IMG</i> tag) will be put in simple HTML in place of this image in the original HTML.
		/// If this flag is not set, no mention of the image will be available in the resulting simple HTML.
		/// </summary>
		// Token: 0x04001E34 RID: 7732
		AddImgAltText = 1,
		/// <summary>
		/// If there is no alternative text for the image, the <i>"image"</i> string will be added as the alternative text. Has no effect if
		/// <see cref="F:MailBee.Mime.HtmlToSimpleHtmlConvertOptions.AddImgAltText" /> flag is not specified.
		/// </summary>
		// Token: 0x04001E35 RID: 7733
		WriteImageIfNoAlt = 2,
		/// <summary>
		/// Make alternative text of the original image a link to the original image. For example, if the original HTML was <i>&lt;img src="http://www.server.com/picture.gif" alt="Our Picture"&gt;</i>,
		/// the following simple HTML is produced: <i>&lt;a href="http://www.server.com/picture.gif"&gt;Our Picture&lt;/a&gt;</i>.
		/// Has no effect if <see cref="F:MailBee.Mime.HtmlToSimpleHtmlConvertOptions.AddImgAltText" /> flag is not specified.
		/// </summary>
		// Token: 0x04001E36 RID: 7734
		MakeLinkForImg = 4
	}
}
