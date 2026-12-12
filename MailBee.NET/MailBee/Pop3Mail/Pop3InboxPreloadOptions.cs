using System;

namespace MailBee.Pop3Mail
{
	/// <summary>
	/// Specifies which elements of the mailbox statistics to download immediately
	/// after successful logging in the mailbox.
	/// <seealso cref="P:MailBee.Pop3Mail.Pop3.InboxPreloadOptions" />
	/// </summary>
	/// <remarks>
	/// <para>Normally (when <see cref="F:MailBee.Pop3Mail.Pop3InboxPreloadOptions.None" /> is used), MailBee
	/// automatically downloads mailbox statistics when required. For instance, if the
	/// application never calls any methods which operate with Unique-ID values
	/// (the methods like <see cref="M:MailBee.Pop3Mail.Pop3.GetMessageUidFromIndex(System.Int32)" />, <i>UIDL</i> POP3 command
	/// will never be issued. If, however, <see cref="M:MailBee.Pop3Mail.Pop3.GetMessageUidFromIndex(System.Int32)" /> gets called,
	/// MailBee will detect <i>UIDL</i> has not been issued yet, and then send this command
	/// to the server. If the developer does not want to rely on automatic download of
	/// mailbox statistics, the options provided by this enumeration can be used.</para>
	/// <para>However, if you deal with large multi-megabyte e-mails, it's strongly recommended to set <see cref="F:MailBee.Pop3Mail.Pop3InboxPreloadOptions.List" /> flag
	/// in <see cref="P:MailBee.Pop3Mail.Pop3.InboxPreloadOptions" /> value prior
	/// to logging into a mailbox. This way MailBee will know the size of each e-mail before downloading and allocate
	/// the buffer of the required size at once. This will eliminate step-by-step memory reallocations during downloading a large e-mail.</para>
	/// </remarks>
	// Token: 0x0200057B RID: 1403
	[Flags]
	public enum Pop3InboxPreloadOptions
	{
		/// <summary>
		/// Do not preload any elements of mailbox statistics (lengths and Unique-ID's of messages). 
		/// </summary>
		// Token: 0x04001FF7 RID: 8183
		None = 0,
		/// <summary>
		/// After successful login, send <i>LIST</i> POP3 command and download the list of lengths
		/// of all messages in the mailbox.
		/// </summary>
		// Token: 0x04001FF8 RID: 8184
		List = 1,
		/// <summary>
		/// After successful login, send <i>UIDL</i> POP3 command and download the list of Unique-ID's
		/// of all messages in the mailbox.
		/// </summary>
		// Token: 0x04001FF9 RID: 8185
		Uidl = 2
	}
}
