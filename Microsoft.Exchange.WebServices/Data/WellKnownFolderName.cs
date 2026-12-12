using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines well known folder names.
	/// </summary>
	// Token: 0x02000251 RID: 593
	public enum WellKnownFolderName
	{
		/// <summary>
		/// The Calendar folder.
		/// </summary>
		// Token: 0x04001280 RID: 4736
		[EwsEnum("calendar")]
		Calendar,
		/// <summary>
		/// The Contacts folder.
		/// </summary>
		// Token: 0x04001281 RID: 4737
		[EwsEnum("contacts")]
		Contacts,
		/// <summary>
		/// The Deleted Items folder
		/// </summary>
		// Token: 0x04001282 RID: 4738
		[EwsEnum("deleteditems")]
		DeletedItems,
		/// <summary>
		/// The Drafts folder.
		/// </summary>
		// Token: 0x04001283 RID: 4739
		[EwsEnum("drafts")]
		Drafts,
		/// <summary>
		/// The Inbox folder.
		/// </summary>
		// Token: 0x04001284 RID: 4740
		[EwsEnum("inbox")]
		Inbox,
		/// <summary>
		/// The Journal folder.
		/// </summary>
		// Token: 0x04001285 RID: 4741
		[EwsEnum("journal")]
		Journal,
		/// <summary>
		/// The Notes folder.
		/// </summary>
		// Token: 0x04001286 RID: 4742
		[EwsEnum("notes")]
		Notes,
		/// <summary>
		/// The Outbox folder.
		/// </summary>
		// Token: 0x04001287 RID: 4743
		[EwsEnum("outbox")]
		Outbox,
		/// <summary>
		/// The Sent Items folder.
		/// </summary>
		// Token: 0x04001288 RID: 4744
		[EwsEnum("sentitems")]
		SentItems,
		/// <summary>
		/// The Tasks folder.
		/// </summary>
		// Token: 0x04001289 RID: 4745
		[EwsEnum("tasks")]
		Tasks,
		/// <summary>
		/// The message folder root.
		/// </summary>
		// Token: 0x0400128A RID: 4746
		[EwsEnum("msgfolderroot")]
		MsgFolderRoot,
		/// <summary>
		/// The root of the Public Folders hierarchy.
		/// </summary>
		// Token: 0x0400128B RID: 4747
		[EwsEnum("publicfoldersroot")]
		[RequiredServerVersion(ExchangeVersion.Exchange2007_SP1)]
		PublicFoldersRoot,
		/// <summary>
		/// The root of the mailbox.
		/// </summary>
		// Token: 0x0400128C RID: 4748
		[EwsEnum("root")]
		Root,
		/// <summary>
		/// The Junk E-mail folder.
		/// </summary>
		// Token: 0x0400128D RID: 4749
		[EwsEnum("junkemail")]
		JunkEmail,
		/// <summary>
		/// The Search Folders folder, also known as the Finder folder.
		/// </summary>
		// Token: 0x0400128E RID: 4750
		[EwsEnum("searchfolders")]
		SearchFolders,
		/// <summary>
		/// The Voicemail folder.
		/// </summary>
		// Token: 0x0400128F RID: 4751
		[EwsEnum("voicemail")]
		VoiceMail,
		/// <summary>
		/// The Dumpster 2.0 root folder.
		/// </summary>
		// Token: 0x04001290 RID: 4752
		[EwsEnum("recoverableitemsroot")]
		[RequiredServerVersion(ExchangeVersion.Exchange2010_SP1)]
		RecoverableItemsRoot,
		/// <summary>
		/// The Dumpster 2.0 soft deletions folder.
		/// </summary>
		// Token: 0x04001291 RID: 4753
		[EwsEnum("recoverableitemsdeletions")]
		[RequiredServerVersion(ExchangeVersion.Exchange2010_SP1)]
		RecoverableItemsDeletions,
		/// <summary>
		/// The Dumpster 2.0 versions folder.
		/// </summary>
		// Token: 0x04001292 RID: 4754
		[EwsEnum("recoverableitemsversions")]
		[RequiredServerVersion(ExchangeVersion.Exchange2010_SP1)]
		RecoverableItemsVersions,
		/// <summary>
		/// The Dumpster 2.0 hard deletions folder.
		/// </summary>
		// Token: 0x04001293 RID: 4755
		[RequiredServerVersion(ExchangeVersion.Exchange2010_SP1)]
		[EwsEnum("recoverableitemspurges")]
		RecoverableItemsPurges,
		/// <summary>
		/// The root of the archive mailbox.
		/// </summary>
		// Token: 0x04001294 RID: 4756
		[RequiredServerVersion(ExchangeVersion.Exchange2010_SP1)]
		[EwsEnum("archiveroot")]
		ArchiveRoot,
		/// <summary>
		/// The message folder root in the archive mailbox.
		/// </summary>
		// Token: 0x04001295 RID: 4757
		[EwsEnum("archivemsgfolderroot")]
		[RequiredServerVersion(ExchangeVersion.Exchange2010_SP1)]
		ArchiveMsgFolderRoot,
		/// <summary>
		/// The Deleted Items folder in the archive mailbox
		/// </summary>
		// Token: 0x04001296 RID: 4758
		[EwsEnum("archivedeleteditems")]
		[RequiredServerVersion(ExchangeVersion.Exchange2010_SP1)]
		ArchiveDeletedItems,
		/// <summary>
		/// The Dumpster 2.0 root folder in the archive mailbox.
		/// </summary>
		// Token: 0x04001297 RID: 4759
		[EwsEnum("archiverecoverableitemsroot")]
		[RequiredServerVersion(ExchangeVersion.Exchange2010_SP1)]
		ArchiveRecoverableItemsRoot,
		/// <summary>
		/// The Dumpster 2.0 soft deletions folder in the archive mailbox.
		/// </summary>
		// Token: 0x04001298 RID: 4760
		[RequiredServerVersion(ExchangeVersion.Exchange2010_SP1)]
		[EwsEnum("archiverecoverableitemsdeletions")]
		ArchiveRecoverableItemsDeletions,
		/// <summary>
		/// The Dumpster 2.0 versions folder in the archive mailbox.
		/// </summary>
		// Token: 0x04001299 RID: 4761
		[EwsEnum("archiverecoverableitemsversions")]
		[RequiredServerVersion(ExchangeVersion.Exchange2010_SP1)]
		ArchiveRecoverableItemsVersions,
		/// <summary>
		/// The Dumpster 2.0 hard deletions folder in the archive mailbox.
		/// </summary>
		// Token: 0x0400129A RID: 4762
		[RequiredServerVersion(ExchangeVersion.Exchange2010_SP1)]
		[EwsEnum("archiverecoverableitemspurges")]
		ArchiveRecoverableItemsPurges,
		/// <summary>
		/// The Sync Issues folder.
		/// </summary>
		// Token: 0x0400129B RID: 4763
		[EwsEnum("syncissues")]
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		SyncIssues,
		/// <summary>
		/// The Conflicts folder
		/// </summary>
		// Token: 0x0400129C RID: 4764
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		[EwsEnum("conflicts")]
		Conflicts,
		/// <summary>
		/// The Local failures folder
		/// </summary>
		// Token: 0x0400129D RID: 4765
		[EwsEnum("localfailures")]
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		LocalFailures,
		/// <summary>
		/// The Server failures folder
		/// </summary>
		// Token: 0x0400129E RID: 4766
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		[EwsEnum("serverfailures")]
		ServerFailures,
		/// <summary>
		/// The Recipient Cache folder
		/// </summary>
		// Token: 0x0400129F RID: 4767
		[EwsEnum("recipientcache")]
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		RecipientCache,
		/// <summary>
		/// The Quick Contacts folder
		/// </summary>
		// Token: 0x040012A0 RID: 4768
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		[EwsEnum("quickcontacts")]
		QuickContacts,
		/// <summary>
		/// Conversation history folder
		/// </summary>
		// Token: 0x040012A1 RID: 4769
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		[EwsEnum("conversationhistory")]
		ConversationHistory,
		/// <summary>
		/// ToDo search folder
		/// </summary>
		// Token: 0x040012A2 RID: 4770
		[RequiredServerVersion(ExchangeVersion.Exchange2013)]
		[EwsEnum("todosearch")]
		ToDoSearch
	}
}
