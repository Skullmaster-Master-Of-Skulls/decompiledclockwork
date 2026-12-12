using System;
using System.Collections;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Provides properties and methods for examining the collection of the <see cref="T:MailBee.ImapMail.Folder" /> objects.
	/// <seealso cref="T:MailBee.ImapMail.Envelope" />
	/// </summary>
	// Token: 0x02000176 RID: 374
	public class FolderCollection : CollectionBase
	{
		// Token: 0x06000CD4 RID: 3284 RVA: 0x00032F7C File Offset: 0x00031F7C
		internal FolderCollection()
		{
		}

		/// <summary>
		/// Gets the <see cref="T:MailBee.ImapMail.Folder" /> object at the specified zero-based index in the collection.
		/// <seealso cref="T:MailBee.ImapMail.Folder" />
		/// </summary>
		/// <param name="index">The zero-based index of the <see cref="T:MailBee.ImapMail.Folder" /> object in the collection.</param>
		/// <value>
		/// A <see cref="T:MailBee.ImapMail.Folder" /> object having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		// Token: 0x1700041C RID: 1052
		public Folder this[int index]
		{
			get
			{
				return (Folder)base.List[index];
			}
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x00032F97 File Offset: 0x00031F97
		internal void a(Folder A_0)
		{
			base.List.Add(A_0);
		}

		/// <summary>
		/// Reverses the order of the list of the folders that are stored in the collection.
		/// <seealso cref="M:MailBee.ImapMail.Imap.DownloadFolders(System.Boolean,System.String,System.String)" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.DeleteFolder(System.String)" />
		/// </summary>
		/// <remarks>
		/// For instance, this method can be used to optimize deleting of folders with their subfolders. Because
		/// it's not usually permitted to delete a folder which contains subfolders, these subfolders must be removed first.
		/// However, mail servers usually place subfolders after their parent folders in the returned folder list. Thus,
		/// it's more efficient to iterate through this collection in descending order, removing subfolders first and their parent folders last.
		/// See <see cref="M:MailBee.ImapMail.Imap.DeleteFolder(System.String)" /> topic for the sample code.
		/// </remarks>
		// Token: 0x06000CD7 RID: 3287 RVA: 0x00032FA6 File Offset: 0x00031FA6
		public void Reverse()
		{
			base.InnerList.Reverse();
		}
	}
}
