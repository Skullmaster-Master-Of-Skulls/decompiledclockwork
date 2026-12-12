using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available modes for automatic saving of the HTML body or related files of the message
	/// into <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" /> location during parsing the message.
	/// <seealso cref="P:MailBee.Mime.MailMessage.Parser" />
	/// <seealso cref="P:MailBee.Mime.MessageParserConfig.AutoSaveHtmlMode" />
	/// </summary>
	/// <remarks>
	/// You can set any of these modes via <see cref="P:MailBee.Mime.MessageParserConfig.AutoSaveHtmlMode">MailMessage.Parser.AutoSaveHtmlMode</see> property.
	/// <note>If you wish to make plain-text messages be saved as HTML files as well (so that it would always be
	/// possible to render any e-mail message just by displaying message.htm file, regardless if the message is HTML or plain-text),
	/// set <see cref="P:MailBee.Mime.MessageParserConfig.PlainToHtmlMode">MailMessage.Parser.PlainToHtmlMode</see> to <see cref="F:MailBee.Mime.PlainToHtmlAutoConvert.IfNoHtml" /> in addition
	/// to setting of <see cref="P:MailBee.Mime.MessageParserConfig.AutoSaveHtmlMode">MailMessage.Parser.AutoSaveHtmlMode</see>.
	/// </note>
	/// <note>Async methods are not compatible with HTML body autosave. Use methods like <see cref="M:MailBee.Mime.MailMessage.SaveHtmlAndRelatedFilesAsync(System.String)" /> directly.</note>
	/// </remarks>
	// Token: 0x02000539 RID: 1337
	public enum HtmlMessageAutoSaving
	{
		/// <summary>
		/// Do nothing.
		/// </summary>
		// Token: 0x04001E4C RID: 7756
		NoAutoSave,
		/// <summary>
		/// Save HTML body of the message into the <i>message.htm</i> file.
		/// All related files will be saved into the same location.
		/// </summary>
		// Token: 0x04001E4D RID: 7757
		SaveMessageHtmAndRelatedFiles,
		/// <summary>
		/// Save HTML body of the message and all related files into a single <i>message.mht</i> file (Web Archive).
		/// </summary>
		// Token: 0x04001E4E RID: 7758
		SaveMessageMht,
		/// <summary>
		/// Save all related objects into <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder">MailMessage.Parser.WorkingFolder</see> and
		/// replace all CIDs in the message HTML body with relatives URIs (in fact, filenames) pointing to the corresponding related files in
		/// <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" />.
		/// </summary>
		// Token: 0x04001E4F RID: 7759
		AlterHtmlBody
	}
}
