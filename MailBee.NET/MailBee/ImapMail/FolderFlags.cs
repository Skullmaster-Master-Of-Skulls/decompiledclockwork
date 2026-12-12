using System;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Defines the standard flags which can be set or examined for IMAP4 folders (mailboxes).
	/// <seealso cref="P:MailBee.ImapMail.Folder.Flags" />
	/// </summary>
	/// <remarks>To examine folder flags, the developer can use <see cref="M:MailBee.ImapMail.Imap.DownloadFolders(System.Boolean,System.String,System.String)" />
	/// method to obtain the collection of folders, and then iterate through returned collection and
	/// examine <see cref="P:MailBee.ImapMail.Folder.Flags" /> property value for each <see cref="T:MailBee.ImapMail.Folder" /> object in
	/// the collection.
	/// <para>Some flags which denote well-known folder types (like <see cref="F:MailBee.ImapMail.FolderFlags.Sent" />, <see cref="F:MailBee.ImapMail.FolderFlags.Drafts" />) can
	/// only be returned in response to XLIST command (only supported by some servers) or by the server which supports SPECIAL-USE extension.
	/// Gmail supports both XLIST and SPECIAL-USE (although it does not actually advertize SPECIAL-USE support in the capabilities).
	/// See <see cref="P:MailBee.ImapMail.Imap.UseXList" /> property for details.</para>
	/// <para>Standard LIST command will return flags for well-known folder types only if SPECIAL-USE extension is supported by the IMAP server.
	/// LSUB command (list subscribed folders only) MAY return these extended flags if SPECIAL-USE is supported (Gmail does, for instance)
	/// but it's up to the server implementation.</para>
	/// <para><see cref="F:MailBee.ImapMail.FolderFlags.HasChildren" /> and <see cref="F:MailBee.ImapMail.FolderFlags.HasNoChildren" /> flags can only be returned if the server supports
	/// CHILDREN extension. Gmail, Yahoo, Microsoft (Outlook.com, Hotmail.com, Live.com) and most other major providers support it.</para>
	/// </remarks>
	// Token: 0x0200017D RID: 381
	[Flags]
	public enum FolderFlags
	{
		/// <summary>
		/// No flags set.
		/// </summary>
		// Token: 0x04000903 RID: 2307
		None = 0,
		/// <summary>
		/// It is not possible for any child levels of hierarchy to exist under this name;
		/// no child levels exist now and none can be created in the future.
		/// </summary>
		// Token: 0x04000904 RID: 2308
		Noinferiors = 1,
		/// <summary>
		///  It is not possible to use this name as a selectable folder.
		/// </summary>
		// Token: 0x04000905 RID: 2309
		Noselect = 2,
		/// <summary>
		/// The folder has been marked "interesting" by the server; the folder probably
		/// contains messages that have been added since the last time the folder was selected.
		/// Note: marked folder is not the same as subscribed folder. It's up to the client to
		/// subscribe/unsubscribe folders; it's up to the server to mark/unmark folders.
		/// </summary>
		// Token: 0x04000906 RID: 2310
		Marked = 4,
		/// <summary>
		/// The folder does not contain any additional messages since the last time the folder was selected.
		/// </summary>
		// Token: 0x04000907 RID: 2311
		Unmarked = 8,
		/// <summary>
		/// The folder is INBOX. Only available in Gmail (XLIST command can return localized INBOX name, this flag lets the client
		/// find which folder is actually INBOX).
		/// </summary>
		// Token: 0x04000908 RID: 2312
		Inbox = 16,
		/// <summary>
		/// The folder is used for draft items. Specifc to XLIST and SPECIAL-USE extensions.
		/// </summary>
		// Token: 0x04000909 RID: 2313
		Drafts = 32,
		/// <summary>
		/// The folder stores sent items. Specifc to XLIST and SPECIAL-USE extensions.
		/// </summary>
		// Token: 0x0400090A RID: 2314
		Sent = 64,
		/// <summary>
		/// The folder stores junk e-mails. The actual flag name is "\Junk" or "\Spam". Specifc to XLIST and SPECIAL-USE extensions.
		/// </summary>
		// Token: 0x0400090B RID: 2315
		Spam = 128,
		/// <summary>
		/// The folder stores deleted e-mails. Specific to XLIST and SPECIAL-USE extensions.
		/// </summary>
		// Token: 0x0400090C RID: 2316
		Trash = 256,
		/// <summary>
		/// The folder is an alias folder which includes some "favorite" e-mails from other folders,
		/// you should check e-mail in this folder with care as you may get doubles of some e-mails from other folders
		/// if you do. The actual flag name is "\Flagged" or "\Starred". Specifc to XLIST and SPECIAL-USE extensions.
		/// </summary>
		// Token: 0x0400090D RID: 2317
		Starred = 512,
		/// <summary>
		/// The folder is an alias folder which includes e-mail from all other folders, you should not check e-mail in it
		/// as you'll get doubles of the e-mails in other folders if you do. The actual flag name is "\AllMail" or "\All".
		/// Specific to XLIST and SPECIAL-USE extensions.
		/// </summary>
		// Token: 0x0400090E RID: 2318
		AllMail = 1024,
		/// <summary>
		/// The folder is an alias folder which includes some "important" e-mails from other folders,
		/// you should check e-mail in this folder with care as you may get doubles of some e-mails from other folders
		/// if you do. Specific to Gmail.
		/// </summary>
		// Token: 0x0400090F RID: 2319
		Important = 2048,
		/// <summary>
		/// This folder is used to archive messages. The meaning of an "archival" mailbox is server-dependent.
		/// Specific to SPECIAL-USE extension.
		/// </summary>
		// Token: 0x04000910 RID: 2320
		Archive = 4096,
		/// <summary>
		/// The folder has sub-folders. Specific to CHILDREN extension.
		/// </summary>
		// Token: 0x04000911 RID: 2321
		HasChildren = 8192,
		/// <summary>
		/// The folder does not have sub-folders, but they can be created there.
		/// If the folder cannot have sub-folders at all, it will bear <see cref="F:MailBee.ImapMail.FolderFlags.Noinferiors" /> flag instead of <see cref="F:MailBee.ImapMail.FolderFlags.HasNoChildren" />.
		/// Specific to CHILDREN extension.
		/// </summary>
		// Token: 0x04000912 RID: 2322
		HasNoChildren = 16384
	}
}
