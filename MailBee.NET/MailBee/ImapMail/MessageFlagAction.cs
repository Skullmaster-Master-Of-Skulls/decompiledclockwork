using System;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Defines actions to be performed with the message flags.
	/// <seealso cref="M:MailBee.ImapMail.Imap.SetMessageFlags(System.String,System.Boolean,System.String,MailBee.ImapMail.MessageFlagAction,System.Boolean)" />
	/// </summary>
	/// <remarks>
	/// <para>It's not error to attempt to remove flags which are not set or add flags which are already
	/// set. The server will simply do nothing in this case. For instance, if the application sets "\Deleted" flag
	/// for two messages and the first message already has this flag set, the first message flags will remain
	/// intact while the second message will acquire the "\Deleted" flag.
	/// </para>
	/// <para>To remove all flags from the message (including both system and server-specific flags),
	/// the developer should call <see cref="M:MailBee.ImapMail.Imap.SetMessageFlags(System.String,System.Boolean,System.String,MailBee.ImapMail.MessageFlagAction,System.Boolean)" /> method passing empty flags and specifying
	/// <see cref="F:MailBee.ImapMail.MessageFlagAction.Replace" /> as <i>action</i> parameter value.</para>
	/// <para>Values with <b>GmailLabel</b> suffix allow for setting Gmail-specific labels instead of ordinary IMAP flags. To use this
	/// functionality, make sure your mail server is Gmail-compatible ("x-gm-ext-1" capability must be listed in <see cref="M:MailBee.ImapMail.Imap.GetExtensions" /> results).
	/// Gmail labels can only be used as strings (not as <see cref="T:MailBee.ImapMail.SystemMessageFlags" /> values) so that you must use <see cref="M:MailBee.ImapMail.Imap.SetMessageFlags(System.String,System.Boolean,System.String,MailBee.ImapMail.MessageFlagAction,System.Boolean)" /> overload to set them.</para>
	/// </remarks>
	// Token: 0x0200017F RID: 383
	public enum MessageFlagAction
	{
		/// <summary>
		/// The specified flags will replace the existing flags of the message.
		/// </summary>
		// Token: 0x0400091E RID: 2334
		Replace,
		/// <summary>
		/// The specified flags will be added to the list of existing flags of the message.
		/// </summary>
		// Token: 0x0400091F RID: 2335
		Add,
		/// <summary>
		/// The specified flags will be removed from the list existing flags of the message.
		/// </summary>
		// Token: 0x04000920 RID: 2336
		Remove,
		/// <summary>
		/// The specified Gmail labels will replace the existing Gmail labels of the message.
		/// </summary>
		// Token: 0x04000921 RID: 2337
		ReplaceGmailLabel,
		/// <summary>
		/// The specified Gmail labels will be added to the list of existing Gmail labels of the message.
		/// </summary>
		// Token: 0x04000922 RID: 2338
		AddGmailLabel,
		/// <summary>
		/// The specified Gmail labels will be removed from the list existing Gmail labels of the message.
		/// </summary>
		// Token: 0x04000923 RID: 2339
		RemoveGmailLabel
	}
}
