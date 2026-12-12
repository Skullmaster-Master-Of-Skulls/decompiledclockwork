using System;
using System.Collections;
using System.Text;
using a;
using a.f;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Provides properties used to examine the status of a single folder of the mail account.
	/// <seealso cref="M:MailBee.ImapMail.Imap.GetFolderStatus(System.String)" />
	/// </summary>
	/// <remarks>To obtain the status of a particular folder, the developer can call
	/// <see cref="M:MailBee.ImapMail.Imap.GetFolderStatus(System.String)" /> method.
	/// <note><see cref="M:MailBee.ImapMail.Imap.GetFolderStatus(System.String)" /> method obtains the status information about
	/// the requested folder without selecting it. The currently selected folder (if any) remains
	/// selected after calling this method.</note>
	/// </remarks>
	// Token: 0x02000178 RID: 376
	public class FolderStatus
	{
		// Token: 0x06000CE1 RID: 3297 RVA: 0x00033170 File Offset: 0x00032170
		private FolderStatus()
		{
			this.a = null;
			this.b = null;
			this.c = -1;
			this.d = -1;
			this.e = -1;
			this.f = -1L;
			this.g = -1L;
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x000331AB File Offset: 0x000321AB
		private FolderStatus(string A_0, string A_1, int A_2, int A_3, int A_4, long A_5, long A_6)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
			this.d = A_3;
			this.e = A_4;
			this.f = A_5;
			this.g = A_6;
		}

		/// <summary>
		/// Gets the full name of the folder including parent folder names if any.
		/// <seealso cref="P:MailBee.ImapMail.FolderStatus.RawFolderName" />
		/// </summary>
		/// <value>The string containing the full name of the folder including parent folder names if any,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the folder name is not available.</value>
		/// <remarks>
		/// <para>
		/// The typical values returned by this property are: "Inbox", "Sent.Orders", "INBOX\From John Doe".
		/// </para>
		/// <para>MailBee automatically decodes international folder names presented in UTF-7 Modified encoding
		/// (see IMAP4 protocol specification in RFC3501 for details on UTF-7 Modified encoding).
		/// <see cref="P:MailBee.ImapMail.FolderStatus.RawFolderName" /> provides access to the original name as it was returned by the server.</para>
		/// </remarks>
		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x000331E8 File Offset: 0x000321E8
		public string FolderName
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the full name of the folder as was returned by the server including parent folder names if any.
		/// <seealso cref="P:MailBee.ImapMail.FolderStatus.FolderName" />
		/// </summary>
		/// <value>The string containing the full name of the folder as was returned by the server including parent folder names if any,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the folder name is not available.
		/// </value>
		/// <remarks>
		/// Unlike <see cref="P:MailBee.ImapMail.FolderStatus.FolderName" />, <see cref="P:MailBee.ImapMail.FolderStatus.RawFolderName" /> is not automatically decoded from UTF-7 Modified encoding.
		/// The developer can use <see cref="P:MailBee.ImapMail.FolderStatus.RawFolderName" /> in conjuction with <see cref="P:MailBee.ImapMail.Imap.Utf7EncodeFolderNames" /> set to <b>false</b>
		/// to preserve the original names of folders when passing them back to the server. This can be useful if the account contains
		/// some folder names encoded with the encoding different from UTF-7M. In this case, automatic re-encoding them into UTF-7M
		/// would cause problems.
		/// </remarks>
		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x000331F0 File Offset: 0x000321F0
		public string RawFolderName
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets the number of messages in the folder.
		/// </summary>
		/// <value>The non-negative <see cref="T:System.Int32" /> value containing the number of messages in the folder,
		/// or -1 if this information is not available.</value>
		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x000331F8 File Offset: 0x000321F8
		public int MessageCount
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Gets the number of recent messages in the folder.
		/// </summary>
		/// <value>The non-negative <see cref="T:System.Int32" /> value containing the number of recent messages in the folder,
		/// or -1 if this information is not available.</value>
		/// <remarks>Recent messages are messages having "\Recent" flag set. See <see cref="F:MailBee.ImapMail.SystemMessageFlags.Recent" /> topic
		/// for more information regarding recent messages.</remarks>
		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x00033200 File Offset: 0x00032200
		public int RecentCount
		{
			get
			{
				return this.d;
			}
		}

		/// <summary>
		/// Gets the number of unseen messages in the folder.
		/// </summary>
		/// <value>The non-negative <see cref="T:System.Int32" /> value containing the number of messages which have not been read,
		/// or -1 if this information is not available.</value>
		/// <remarks>
		/// Unseen (unread) messages are messages not having "\Seen" flag set. See <see cref="F:MailBee.ImapMail.SystemMessageFlags.Seen" /> topic
		/// for more information regarding unread messages.
		/// <note>This value is different from <see cref="P:MailBee.ImapMail.Imap.Unseen" /> which returns the ordinal message number of the first unseen
		/// message in the folder, not the count of the unseen messages.</note>
		/// </remarks>
		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x00033208 File Offset: 0x00032208
		public int UnseenCount
		{
			get
			{
				return this.e;
			}
		}

		/// <summary>
		/// Gets the next UID value to be assigned to a new message.
		/// </summary>
		/// <value>The positive 32-bit <see cref="T:System.Int64" /> value containing the next UID value of the folder,
		/// or -1 if this information is not available.</value>
		/// <remarks>
		/// This is the UID value which will be assigned to a new message when it's gets placed to the folder.
		/// <see cref="P:MailBee.ImapMail.FolderStatus.UidNext" /> value conforms the following conditions: first, the next UID value WILL NOT change
		/// unless new messages are added to the mailbox; and second, the next UID value WILL change whenever
		/// new messages are added to the folder, even if those new messages are subsequently expunged.
		/// </remarks>
		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x00033210 File Offset: 0x00032210
		public long UidNext
		{
			get
			{
				return this.f;
			}
		}

		/// <summary>
		/// Gets the UID validity value of the folder.
		/// </summary>
		/// <value>The positive 32-bit <see cref="T:System.Int64" /> value containing the UID validity value of the folder,
		/// or -1 if this information is not available.</value>
		/// <remarks>
		/// <para>
		/// If UIDs from an earlier session fail to persist in this session,
		/// the <see cref="P:MailBee.ImapMail.FolderStatus.UidValidity" /> value will be greater than the one used in the earlier session.
		/// </para>
		/// <para>The client may save this property value for each folder and then, on each new session, compare saved value
		/// with the value obtained from the server. If UID validity value returned by the server in the current session
		/// is larger than saved value, the client cannot rely the UIDs of messages in the folder
		/// are the same as they were during the earlier session. However, mail servers which fail to
		/// persist UIDs between sessions are very uncommon nowadays.</para>
		/// </remarks>
		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000CE9 RID: 3305 RVA: 0x00033218 File Offset: 0x00032218
		public long UidValidity
		{
			get
			{
				return this.g;
			}
		}

		/// <summary>
		/// Gets if the server response containing the folder status information has been successfully parsed. 
		/// </summary>
		/// <value><b>true</b> if the server response containing the folder status information was correct; <b>false</b> otherwise.</value>
		/// <remarks>
		/// <para>Due to complexity of IMAP4 responses, some server implementations fail to produce
		/// 100% correct responses sometimes. If MailBee cannot parse the folder status response,
		/// it sets <see cref="P:MailBee.ImapMail.FolderStatus.IsValid" /> to <b>false</b>.
		/// </para>
		/// <para>When the folder status response is correct (<see cref="P:MailBee.ImapMail.FolderStatus.IsValid" /> is <b>true</b>), all
		/// numeric values are non-negative, and <see cref="P:MailBee.ImapMail.FolderStatus.FolderName" /> is not a null reference (<b>Nothing</b> in Visual Basic).</para>
		/// </remarks>
		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x00033220 File Offset: 0x00032220
		public bool IsValid
		{
			get
			{
				return this.a != null && this.c > -1 && this.d > -1 && this.e > -1 && this.f > -1L && this.g > -1L;
			}
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x0003325C File Offset: 0x0003225C
		internal static FolderStatus a(ArrayList A_0, Encoding A_1)
		{
			if (A_0 == null || A_0.Count < 2)
			{
				return null;
			}
			string text = null;
			try
			{
				text = ((ao)A_0[0]).a(A_1);
			}
			catch
			{
				return null;
			}
			Hashtable hashtable = global::a.f.s.c(A_0[1] as ArrayList, A_1);
			int num = (hashtable.ContainsKey("MESSAGES") ? ((int)hashtable["MESSAGES"]) : (-1));
			int num2 = (hashtable.ContainsKey("RECENT") ? ((int)hashtable["RECENT"]) : (-1));
			int num3 = (hashtable.ContainsKey("UNSEEN") ? ((int)hashtable["UNSEEN"]) : (-1));
			long num4 = (hashtable.ContainsKey("UIDNEXT") ? ((long)hashtable["UIDNEXT"]) : (-1L));
			long num5 = (hashtable.ContainsKey("UIDVALIDITY") ? ((long)hashtable["UIDVALIDITY"]) : (-1L));
			return new FolderStatus(global::a.f.f.a(text), text, num, num2, num3, num4, num5);
		}

		// Token: 0x040008CD RID: 2253
		private string a;

		// Token: 0x040008CE RID: 2254
		private string b;

		// Token: 0x040008CF RID: 2255
		private int c;

		// Token: 0x040008D0 RID: 2256
		private int d;

		// Token: 0x040008D1 RID: 2257
		private int e;

		// Token: 0x040008D2 RID: 2258
		private long f;

		// Token: 0x040008D3 RID: 2259
		private long g;
	}
}
