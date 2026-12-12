using System;
using a;
using MailBee.Mime;

namespace MailBee.Pop3Mail
{
	/// <summary>
	/// Contains the event data for <see cref="E:MailBee.Pop3Mail.Pop3.MessageDownloaded" /> event.
	/// </summary>
	// Token: 0x0200057D RID: 1405
	public class Pop3MessageDownloadedEventArgs : CommonEventArgs
	{
		// Token: 0x06002F39 RID: 12089 RVA: 0x000DFE65 File Offset: 0x000DEE65
		internal Pop3MessageDownloadedEventArgs(int A_0, int A_1, MailMessage A_2, bc A_3)
			: base(A_3)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
		}

		/// <summary>
		/// Gets the message number (ordinal position in the mailbox) of the downloaded message.
		/// </summary>
		/// <value>An integer value in the range 1 to <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />,
		/// representing the message number of the downloaded message.</value>
		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06002F3A RID: 12090 RVA: 0x000DFE84 File Offset: 0x000DEE84
		public int MessageNumber
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the length (in bytes) of the server response containing the downloaded message data.
		/// </summary>
		/// <value>The length (in bytes) of the server response containing the downloaded message data.</value>
		/// <remarks>The length of the server response containing the downloaded message data is always
		/// greater than the length of the message data itself (usually by 1-2%). This is due to presence
		/// some additional information in the response, which is then stripped away.</remarks>
		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06002F3B RID: 12091 RVA: 0x000DFE8C File Offset: 0x000DEE8C
		public int DataLength
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets or sets the mail message which had been downloaded.
		/// </summary>
		/// <value>A reference to the mail message which had been just downloaded, or a null reference
		/// (<b>Nothing</b> in Visual Basic) if there had been no message data in the server response.</value>
		/// <remarks>
		/// <para>When this property value is a null reference, this usually means the mail server replied with
		/// a negative response instead of a message data. For instance, this may happen on attempt to download a messsage
		/// which had already been marked as deleted during the current POP3 session. In this case, the corresponding method
		/// of <see cref="T:MailBee.Pop3Mail.Pop3" /> class which had been used to download message(s) will throw an exception after the method has
		/// finished receiving data from the POP3 server.</para>
		/// <para>The developer can also manually set this property value to a null reference to avoid
		/// inclusion of this message into the resulting <see cref="T:MailBee.Mime.MailMessageCollection" />. For methods returning a single message
		/// (such as <see cref="M:MailBee.Pop3Mail.Pop3.DownloadEntireMessage(System.Int32)" />), the result will be a null reference.</para>
		/// <para>Setting this property to a null reference is also useful for downloading very large number of messages at once
		/// (when they won't fit in memory). In this case, the developer can save each message to database/disk in <see cref="E:MailBee.Pop3Mail.Pop3.MessageDownloaded" />
		/// event handler and then set <see cref="P:MailBee.Pop3Mail.Pop3MessageDownloadedEventArgs.DownloadedMessage" /> to a null reference to free the resources. This is efficient
		/// and memory conservative appoach.</para>
		/// </remarks>
		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06002F3C RID: 12092 RVA: 0x000DFE94 File Offset: 0x000DEE94
		// (set) Token: 0x06002F3D RID: 12093 RVA: 0x000DFE9C File Offset: 0x000DEE9C
		public MailMessage DownloadedMessage
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x04001FFA RID: 8186
		private int a;

		// Token: 0x04001FFB RID: 8187
		private int b;

		// Token: 0x04001FFC RID: 8188
		private MailMessage c;
	}
}
