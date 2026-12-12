using System;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Represents a set of UIDs assigned to the copied or uploaded messages
	/// and other related information returned by the IMAP4 server which supports
	/// UIDPLUS extension.
	/// <seealso cref="M:MailBee.ImapMail.Imap.GetExtension(System.String)" />
	/// <seealso cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" />
	/// <seealso cref="M:MailBee.ImapMail.Imap.CopyMessages(System.String,System.Boolean,System.String,MailBee.ImapMail.UidPlusResult)" />
	/// <seealso cref="M:MailBee.ImapMail.Imap.MoveMessages(System.String,System.Boolean,System.String,MailBee.ImapMail.UidPlusResult)" />
	/// </summary>
	/// <remarks>
	/// <para>If the server supports UIDPLUS extension (RFC2359), this
	/// allows the client (MailBee) to obtain the information about UIDs of uploaded, copied,
	/// or moved messages, which may be useful if the application needs to save this
	/// information somewhere (usually, in a database). In this case, the developer
	/// can pass a reference to the <see cref="T:MailBee.ImapMail.UidPlusResult" /> object instance to the corresponding method
	/// of <see cref="T:MailBee.ImapMail.Imap" /> class (such as <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" />), call the method,
	/// and then examine the <see cref="T:MailBee.ImapMail.UidPlusResult" /> object properties.</para>
	/// <para>If, however, the server does not support
	/// UIDPLUS, the application may fall back to using UIDNEXT value to
	/// learn UID to be assigned to any new message in the folder. See the sample code and remarks in
	/// <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> topic for details.</para>
	/// </remarks>
	// Token: 0x0200019A RID: 410
	public class UidPlusResult
	{
		// Token: 0x06000EB2 RID: 3762 RVA: 0x000367CB File Offset: 0x000357CB
		public UidPlusResult()
		{
			this.a(false);
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x000367DA File Offset: 0x000357DA
		internal void a(bool A_0)
		{
			this.a = A_0;
			this.b = false;
			this.c = null;
			this.d = null;
			this.e = null;
			this.f = null;
			this.g = -1L;
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x0003680E File Offset: 0x0003580E
		internal void a(bool A_0, string A_1, string A_2, long A_3)
		{
			this.a = A_0;
			this.b = true;
			this.c = A_1;
			this.d = A_2;
			this.e = null;
			this.f = null;
			this.g = A_3;
		}

		/// <summary>
		/// Gets whether UIDPLUS is supported by the server.
		/// </summary>
		/// <value><b>true</b> if UIDPLUS capability is supported; otherwise, <b>false</b>.</value>
		/// <remarks>The value of this property is set during calling the <see cref="T:MailBee.ImapMail.Imap" /> class method
		/// this <see cref="T:MailBee.ImapMail.UidPlusResult" /> object has been passed to.</remarks>
		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x00036842 File Offset: 0x00035842
		public bool IsSupported
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets whether UIDPLUS info in the response data is valid.
		/// </summary>
		/// <value><b>true</b> if UIDPLUS data is valid; otherwise, <b>false</b>.</value>
		/// <remarks>
		/// The value of this property is set during calling the <see cref="T:MailBee.ImapMail.Imap" /> class method
		/// this <see cref="T:MailBee.ImapMail.UidPlusResult" /> object has been passed to. If it's <b>false</b>, most other values are not set. This may occur if:
		/// <list type="bullet">
		/// <item><description>The <see cref="T:MailBee.ImapMail.UidPlusResult" /> instance has just been created (not yet passed to any method which sets its values).</description></item>
		/// <item><description>The copy/move operation affected zero messages.</description></item>
		/// <item><description>The server does not support UIDPLUS or claims to support UIDPLUS but incorrectly sets its info in the response.</description></item>
		/// </list>
		/// </remarks>
		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000EB6 RID: 3766 RVA: 0x0003684A File Offset: 0x0003584A
		public bool IsValid
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets the UID sequence of the messages being copied/moved from the current folder.
		/// </summary>
		/// <value>The string containing the UID sequence of the messages being copied/moved from the current folder,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if UIDPLUS extension is not supported
		/// or the messages were not copied or moved.</value>
		/// <remarks>
		/// <para>After copying or moving messages, this property contains the UID sequence
		/// of the copied/moved messages in the source folder (which is the currently selected folder).
		/// For instance, if the message with UID 567 was copied from "Inbox" folder into "Sent" folder
		/// and was assigned UID 13 in "Sent" folder, this property will return "567".
		/// </para>
		/// <para><see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> method sets this property to null.</para>
		/// </remarks>
		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x00036852 File Offset: 0x00035852
		public string SrcUidString
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Gets the UID sequence of the messages been uploaded/copied/moved into the target folder.
		/// </summary>
		/// <value>The string containing the UID sequence of the messages been copied/moved into the target folder,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if UIDPLUS extension is not supported
		/// or the messages were not copied or moved.</value>
		/// <remarks>
		/// <para>After copying or moving messages, this property contains the UID sequence
		/// of the messages copied/moved into the destination folder.
		/// For instance, if the message with UID 567 was copied from "Inbox" folder into "Sent" folder
		/// and was assigned UID 13 in "Sent" folder, this property will return "13".
		/// </para>
		/// <para><see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> method sets this property to the UID assigned to the uploaded message
		/// (or null if UIDPLUS is not supported by the server).</para>
		/// </remarks>
		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x0003685A File Offset: 0x0003585A
		public string DestUidString
		{
			get
			{
				return this.d;
			}
		}

		/// <summary>
		/// Gets the UIDVALIDITY of the folder the messages have been uploaded/copied/moved into.
		/// <seealso cref="P:MailBee.ImapMail.Imap.UidValidity" />
		/// </summary>
		/// <value>The new UIDVALIDITY value of the target folder after completion of uploading/copying/moving messages into this folder,
		/// or -1 if UIDPLUS is not supported by the server.
		/// </value>
		/// <remarks>For more information regarding UIDVALIDITY, see <see cref="P:MailBee.ImapMail.Imap.UidValidity" /> topic.</remarks>
		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x00036862 File Offset: 0x00035862
		public long DestUidValidity
		{
			get
			{
				return this.g;
			}
		}

		/// <summary>
		/// Gets the UID collection of the messages being copied/moved from the current folder.
		/// </summary>
		/// <value>The collection of UIDs of the messages being copied/moved from the current folder,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if UIDPLUS extension is not supported
		/// or the messages were not copied or moved.</value>
		/// <remarks>
		/// <para>After copying or moving messages, this property contains the UIDs
		/// of the copied/moved messages in the source folder (which is the currently selected folder).
		/// For instance, if the messages with UIDs 567 and 680 were moved from "Inbox" folder into "Sent" folder
		/// and were assigned UID 13 and 14 in "Sent" folder, this property will return the collection
		/// containing UIDs 567 and 680.
		/// </para>
		/// <para><see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> method sets this property to null.</para>
		/// </remarks>
		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000EBA RID: 3770 RVA: 0x0003686A File Offset: 0x0003586A
		public UidCollection SrcUids
		{
			get
			{
				if (this.e == null && this.c != null)
				{
					this.e = UidCollection.Parse(this.c);
				}
				return this.e;
			}
		}

		/// <summary>
		/// Gets the UID collection of the messages been uploaded/copied/moved into the target folder.
		/// </summary>
		/// <value>The collection of UIDs of the messages been copied/moved into the target folder,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if UIDPLUS extension is not supported
		/// or the messages were not copied or moved.</value>
		/// <remarks>
		/// <para>After copying or moving messages, this property contains the UIDs
		/// of the messages copied/moved into the destination folder.
		/// For instance, if the messages with UIDs 567 and 680 were moved from "Inbox" folder into "Sent" folder
		/// and were assigned UID 13 and 14 in "Sent" folder, this property will return the collection
		/// containing UIDs 13 and 14.
		/// </para>
		/// <para><see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> method initializes this collection with the UID assigned to the uploaded message
		/// (or null if UIDPLUS is not supported by the server).</para>
		/// </remarks>
		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000EBB RID: 3771 RVA: 0x00036893 File Offset: 0x00035893
		public UidCollection DestUids
		{
			get
			{
				if (this.f == null && this.d != null)
				{
					this.f = UidCollection.Parse(this.d);
				}
				return this.f;
			}
		}

		// Token: 0x0400094F RID: 2383
		private bool a;

		// Token: 0x04000950 RID: 2384
		private bool b;

		// Token: 0x04000951 RID: 2385
		private string c;

		// Token: 0x04000952 RID: 2386
		private string d;

		// Token: 0x04000953 RID: 2387
		private UidCollection e;

		// Token: 0x04000954 RID: 2388
		private UidCollection f;

		// Token: 0x04000955 RID: 2389
		private long g;
	}
}
