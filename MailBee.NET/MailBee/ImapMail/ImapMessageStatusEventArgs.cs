using System;
using a;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Contains the event data for <see cref="E:MailBee.ImapMail.Imap.MessageStatus" /> event.
	/// </summary>
	// Token: 0x02000188 RID: 392
	public class ImapMessageStatusEventArgs : CommonEventArgs
	{
		// Token: 0x06000E49 RID: 3657 RVA: 0x000358F1 File Offset: 0x000348F1
		internal ImapMessageStatusEventArgs(string A_0, int A_1, MessageFlagSet A_2, bc A_3)
			: base(A_3)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
		}

		/// <summary>
		/// Gets the status string of the current response.
		/// </summary>
		/// <value>The string containing the status response string in uppercase form.</value>
		/// <remarks>This can be one of the following values: "EXISTS", "RECENT", "EXPUNGE", "FETCH".</remarks>
		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x00035910 File Offset: 0x00034910
		public string StatusID
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the count or index of message(s) mentioned in the current response.
		/// <seealso cref="P:MailBee.ImapMail.ImapMessageStatusEventArgs.StatusID" />
		/// </summary>
		/// <value>For "EXISTS" and "RECENT" responses, returns the count of all or recent messages in the folder;
		/// for "EXPUNGE" or "FETCH" responses, returns the index of the message which was purged or whose flags were modified.</value>
		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x00035918 File Offset: 0x00034918
		public int MessageCountOrIndex
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets the new value of the message flags.
		/// <seealso cref="P:MailBee.ImapMail.ImapMessageStatusEventArgs.StatusID" />
		/// </summary>
		/// <value>For "FETCH" response, returns a reference to the <see cref="T:MailBee.ImapMail.MessageFlagSet" /> object containing the flags of the message;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).</value>
		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x00035920 File Offset: 0x00034920
		public MessageFlagSet Flags
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x0400093B RID: 2363
		private string a;

		// Token: 0x0400093C RID: 2364
		private int b;

		// Token: 0x0400093D RID: 2365
		private MessageFlagSet c;
	}
}
