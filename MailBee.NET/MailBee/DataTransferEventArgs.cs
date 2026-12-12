using System;
using System.Net;
using a;

namespace MailBee
{
	/// <summary>
	/// Contains the event data for data sending/receiving events (such as
	/// <see cref="E:MailBee.SmtpMail.Smtp.DataSent">Smtp.DataSent</see>,
	/// <see cref="E:MailBee.SmtpMail.Smtp.DataReceived">Smtp.DataReceived</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.DataSent">Pop3.DataSent</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.DataReceived">Pop3.DataReceived</see>,
	/// <see cref="E:MailBee.ImapMail.Imap.DataSent">Imap.DataSent</see>,
	/// <see cref="E:MailBee.ImapMail.Imap.DataReceived">Imap.DataReceived</see>).
	/// </summary>
	// Token: 0x0200003F RID: 63
	public class DataTransferEventArgs : CommonEventArgs
	{
		// Token: 0x06000192 RID: 402 RVA: 0x00007F88 File Offset: 0x00006F88
		internal DataTransferEventArgs(byte[] A_0, ai A_1, bc A_2)
			: base(A_2)
		{
			this.a = A_0;
			this.b = A_1;
		}

		/// <summary>
		/// Gets a reference to the data block (chunk) sent or received.
		/// </summary>
		/// <value>The data chunk which was sent or received.</value>
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00007F9F File Offset: 0x00006F9F
		public byte[] Data
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets a reference to the end point of the server host.
		/// </summary>
		/// <value>The end point which provides information about IP address and port of the
		/// connection with the server.</value>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00007FA7 File Offset: 0x00006FA7
		public IPEndPoint RemoteEndPoint
		{
			get
			{
				return this.b.d();
			}
		}

		/// <summary>
		/// Gets the host name of the server.
		/// </summary>
		/// <value>A string indicating the host name of the server.</value>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00007FB4 File Offset: 0x00006FB4
		public string RemoteHostName
		{
			get
			{
				return this.b.b();
			}
		}

		/// <summary>
		/// Gets application-level protocol of the current connection.
		/// </summary>
		/// <value>The protocol of the current connection, or <see cref="F:MailBee.TopLevelProtocolType.Unknown" />
		/// if the protocol is unknown.</value>
		/// <remarks>This value indicates the protocol this connection is used for.</remarks>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00007FC1 File Offset: 0x00006FC1
		public TopLevelProtocolType Protocol
		{
			get
			{
				return this.b.e();
			}
		}

		// Token: 0x0400015D RID: 349
		private byte[] a;

		// Token: 0x0400015E RID: 350
		private ai b;
	}
}
