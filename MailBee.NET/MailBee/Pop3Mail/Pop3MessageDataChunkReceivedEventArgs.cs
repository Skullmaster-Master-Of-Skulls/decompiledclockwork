using System;
using a;

namespace MailBee.Pop3Mail
{
	/// <summary>
	/// Contains the event data for <see cref="E:MailBee.Pop3Mail.Pop3.MessageDataChunkReceived" /> event.
	/// </summary>
	// Token: 0x0200057F RID: 1407
	public class Pop3MessageDataChunkReceivedEventArgs : CommonEventArgs
	{
		// Token: 0x06002F42 RID: 12098 RVA: 0x000DFEA5 File Offset: 0x000DEEA5
		internal Pop3MessageDataChunkReceivedEventArgs(int A_0, int A_1, int A_2, int A_3, bc A_4)
			: base(A_4)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
			this.d = A_3;
		}

		/// <summary>
		/// Gets the message number (ordinal position in the mailbox) of the downloaded message.
		/// </summary>
		/// <value>An integer value in the range 1 to <see cref="P:MailBee.Pop3Mail.Pop3.InboxMessageCount" />,
		/// representing the message number of the downloaded message.</value>
		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06002F43 RID: 12099 RVA: 0x000DFECC File Offset: 0x000DEECC
		public int MessageNumber
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the number of bytes received from the server during the operation which raised the
		/// current event.
		/// </summary>
		/// <value>The number of bytes received from the server during the operation which raised the
		/// current event.</value>
		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06002F44 RID: 12100 RVA: 0x000DFED4 File Offset: 0x000DEED4
		public int BytesJustReceived
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets the total length (in bytes) of the already received data of the message currently
		/// being downloaded. 
		/// </summary>
		/// <value>The total length (in bytes) of the already received data of the message currently
		/// being downloaded, including the bytes just received.</value>
		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06002F45 RID: 12101 RVA: 0x000DFEDC File Offset: 0x000DEEDC
		public int TotalBytesReceived
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Gets the expected length (in bytes) of the source data of the message being downloaded.
		/// </summary>
		/// <value>The expected length (in bytes) of the source data of the message being downloaded,
		/// or -1 if no estimation can be made.</value>
		/// <remarks>This property can be used to evaluate download progress of the current message
		/// being downloaded. However, its value is not 100% accurate because it's taken
		/// from the message size as reported by the server while actual length of the server
		/// response containing the message data is always greater (by 1-2%) due to presence
		/// some additional information in the response.
		/// <note>If partial messages are downloaded (such as message headers), this property
		/// returns -1, since the POP3 protocol has no feature to learn the length of a message header
		/// without downloading it. Only lengths of entire messages can be obtained. However,
		/// usually it's not a problem - since a message header is usually short, it is, anyway, received
		/// in a single network operation (which usually delivers 4-8 Kbytes of data).</note></remarks>
		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06002F46 RID: 12102 RVA: 0x000DFEE4 File Offset: 0x000DEEE4
		public int EstimatedDataLength
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x04001FFD RID: 8189
		private int a;

		// Token: 0x04001FFE RID: 8190
		private int b;

		// Token: 0x04001FFF RID: 8191
		private int c;

		// Token: 0x04002000 RID: 8192
		private int d;
	}
}
