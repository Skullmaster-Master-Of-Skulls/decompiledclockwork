using System;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Defines the standard (system) flags which can be set or examined for mail messages in the folder.
	/// <seealso cref="T:MailBee.ImapMail.MessageFlagSet" />
	/// </summary>
	/// <remarks>
	/// <para>To examine flags of an existing message (or messages), the developer can use
	/// <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32)" /> method setting
	/// <see cref="F:MailBee.ImapMail.EnvelopeParts.Flags" /> bit in <i>parts</i> parameter value. Then, the developer
	/// should iterate through the returned <see cref="T:MailBee.ImapMail.EnvelopeCollection" /> and examine <see cref="P:MailBee.ImapMail.Envelope.Flags">Envelope.Flags</see>
	/// property value. This property returns <see cref="T:MailBee.ImapMail.MessageFlagSet" /> object which represents
	/// all flags of the message including both system flags and non-standard flags.</para>
	/// <para>System flags can be examined via <see cref="P:MailBee.ImapMail.MessageFlagSet.SystemFlags" /> property of <see cref="T:MailBee.ImapMail.MessageFlagSet" />
	/// object.</para>
	/// <para>To set specific system flags for messages, the developer can use
	/// <see cref="M:MailBee.ImapMail.Imap.SetMessageFlags(System.String,System.Boolean,MailBee.ImapMail.SystemMessageFlags,MailBee.ImapMail.MessageFlagAction)" /> method.</para>
	/// <para>See <see cref="T:MailBee.ImapMail.MessageFlagSet" /> topic on more information regarding message flags.</para>
	/// </remarks>
	// Token: 0x0200017E RID: 382
	[Flags]
	public enum SystemMessageFlags
	{
		/// <summary>
		/// No flags set.
		/// </summary>
		// Token: 0x04000914 RID: 2324
		None = 0,
		/// <summary>
		/// Message has been read.
		/// </summary>
		// Token: 0x04000915 RID: 2325
		Seen = 1,
		/// <summary>
		/// Message has been answered.
		/// </summary>
		// Token: 0x04000916 RID: 2326
		Answered = 2,
		/// <summary>
		/// Message is "flagged" for urgent/special attention.
		/// </summary>
		// Token: 0x04000917 RID: 2327
		Flagged = 4,
		/// <summary>
		/// Message is "deleted" for removal by later <see cref="M:MailBee.ImapMail.Imap.Expunge" /> or <see cref="M:MailBee.ImapMail.Imap.Close" />.
		/// </summary>
		// Token: 0x04000918 RID: 2328
		Deleted = 8,
		/// <summary>
		/// Message has not completed composition (marked as a draft).
		/// </summary>
		// Token: 0x04000919 RID: 2329
		Draft = 16,
		/// <summary>
		/// Message is "recently" arrived in this folder.  This session is the first session
		/// to have been notified about this message; if the session is read-write (the folder was selected with <see cref="M:MailBee.ImapMail.Imap.SelectFolder(System.String)" />
		/// method), subsequent sessions will not see "\Recent" set for this message. If the folder was selected in read-only mode
		/// (using <see cref="M:MailBee.ImapMail.Imap.ExamineFolder(System.String)" /> method), "\Recent" flag will not be removed from the message.
		/// This flag can not be altered by the client.
		/// </summary>
		// Token: 0x0400091A RID: 2330
		Recent = 32,
		/// <summary>
		/// "\*" flag. This special flag may appear only in <see cref="P:MailBee.ImapMail.MessageFlagSet.SystemFlags">Imap.PermanentFlags.SystemFlags</see> value.
		/// If it's present, it indicates it's possible to create new flags in this folder by attempting to set those flags for messages.
		/// </summary>
		// Token: 0x0400091B RID: 2331
		CanCreate = 64,
		/// <summary>
		/// There are some other (non-system) flags set. The developer may examine <see cref="P:MailBee.ImapMail.MessageFlagSet.AllFlags" /> property of
		/// <see cref="T:MailBee.ImapMail.MessageFlagSet" /> object to get the list of all flags set.
		/// </summary>
		// Token: 0x0400091C RID: 2332
		Other = 128
	}
}
