using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available modes of maintaining the unique message folder associated with the mail message.
	/// </summary>
	/// <remarks>
	/// <para>When using <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles(System.String,MailBee.Mime.VirtualMappingType,MailBee.Mime.MessageFolderBehavior)" />
	/// method to save message files into temporary location, the developer has option to tell MailBee to create
	/// a unique folder in <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" /> and place all message files there, not in
	/// <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" /> itself. This is useful when multiple messages are processed simultaneously
	/// (such as in a web application which is accessed by multiple users).
	/// </para>
	/// <para>If the option to create a unique folder is selected, the name of this folder is generated as:<br />
	/// <c>WorkingFolder + "\" + SHA1Digest(Message-ID)</c>.</para>
	/// <note>
	/// MailBee neither saves anything to disk nor creates any folders unless the developer explicitly requests this
	/// (for instance, calls <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles(System.String,MailBee.Mime.VirtualMappingType,MailBee.Mime.MessageFolderBehavior)" /> method).
	/// Anyway, messages get parsed directly in memory.
	/// </note>
	/// </remarks>
	// Token: 0x02000542 RID: 1346
	public enum MessageFolderBehavior
	{
		/// <summary>
		/// On <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles(System.String,MailBee.Mime.VirtualMappingType,MailBee.Mime.MessageFolderBehavior)" /> method call,
		/// create temporary folder in <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" /> and place the message files there.
		/// Once the <see cref="T:MailBee.Mime.MailMessage" /> object is deleted or <see cref="M:MailBee.Mime.MailMessage.Dispose" /> is called, this folder will be automatically removed with all its contents.
		/// </summary>
		// Token: 0x04001E85 RID: 7813
		CreateAndDelete,
		/// <summary>
		/// Similar to <see cref="F:MailBee.Mime.MessageFolderBehavior.CreateAndDelete" />, but the unique folder will not be deleted on <see cref="T:MailBee.Mime.MailMessage" /> object
		/// destruction. This is useful in web applications where <see cref="T:MailBee.Mime.MailMessage" /> object exists only for the time of generating response
		/// to the client. The developer should remember the folder name (using <see cref="M:MailBee.Mime.MessageParserConfig.GetMessageFolder" /> method) and
		/// delete it later (when the message is no longer needed).
		/// </summary>
		// Token: 0x04001E86 RID: 7814
		CreateOnly,
		/// <summary>
		/// Do not create a unique folder and place all the files directly in <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" />.
		/// No files or folders will be deleted on <see cref="T:MailBee.Mime.MailMessage" /> object destruction.
		/// </summary>
		// Token: 0x04001E87 RID: 7815
		DoNotCreate
	}
}
