using System;
using System.Net;
using a;

namespace MailBee
{
	/// <summary>
	/// Contains the event data for <b>LoggedIn</b> events (such as
	/// <see cref="E:MailBee.SmtpMail.Smtp.LoggedIn">Smtp.LoggedIn</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.LoggedIn">Pop3.LoggedIn</see> or
	/// <see cref="E:MailBee.ImapMail.Imap.LoggedIn">Imap.LoggedIn</see>).
	/// </summary>
	// Token: 0x02000060 RID: 96
	public class LoggedInEventArgs : CommonEventArgs
	{
		// Token: 0x0600038C RID: 908 RVA: 0x00008EBF File Offset: 0x00007EBF
		internal LoggedInEventArgs(ai A_0, bc A_1)
			: base(A_1)
		{
			this.a = A_0;
		}

		/// <summary>
		/// Gets a reference to the end point of the server host.
		/// </summary>
		/// <value>The end point which provides information about IP address and port of the
		/// connection with the server.</value>
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00008ECF File Offset: 0x00007ECF
		public IPEndPoint RemoteEndPoint
		{
			get
			{
				return this.a.d();
			}
		}

		/// <summary>
		/// Gets the host name of the server.
		/// </summary>
		/// <value>A string indicating the host name of the server.</value>
		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600038E RID: 910 RVA: 0x00008EDC File Offset: 0x00007EDC
		public string RemoteHostName
		{
			get
			{
				return this.a.b();
			}
		}

		/// <summary>
		/// Gets application-level protocol of the current connection.
		/// </summary>
		/// <value>The protocol of the current connection, or <see cref="F:MailBee.TopLevelProtocolType.Unknown" />
		/// if the protocol is unknown.</value>
		/// <remarks>This value indicates the protocol this connection is used for.</remarks>
		// Token: 0x17000218 RID: 536
		// (get) Token: 0x0600038F RID: 911 RVA: 0x00008EE9 File Offset: 0x00007EE9
		public TopLevelProtocolType Protocol
		{
			get
			{
				return this.a.e();
			}
		}

		// Token: 0x04000169 RID: 361
		private ai a;
	}
}
