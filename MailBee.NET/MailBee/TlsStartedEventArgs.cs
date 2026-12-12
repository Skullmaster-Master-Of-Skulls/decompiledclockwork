using System;
using System.Net;
using a;

namespace MailBee
{
	/// <summary>
	/// Contains the event data for <b>TlsStarted</b> events (such as
	/// <see cref="E:MailBee.SmtpMail.Smtp.TlsStarted">Smtp.TlsStarted</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.TlsStarted">Pop3.TlsStarted</see> or
	/// <see cref="E:MailBee.ImapMail.Imap.TlsStarted">Imap.TlsStarted</see>).
	/// </summary>
	// Token: 0x0200005E RID: 94
	public class TlsStartedEventArgs : CommonEventArgs
	{
		// Token: 0x06000384 RID: 900 RVA: 0x00008E88 File Offset: 0x00007E88
		internal TlsStartedEventArgs(ai A_0, bc A_1)
			: base(A_1)
		{
			this.a = A_0;
		}

		/// <summary>
		/// Gets a reference to the end point of the server host.
		/// </summary>
		/// <value>The end point which provides information about IP address and port of the
		/// connection with the server.</value>
		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00008E98 File Offset: 0x00007E98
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
		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00008EA5 File Offset: 0x00007EA5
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
		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00008EB2 File Offset: 0x00007EB2
		public TopLevelProtocolType Protocol
		{
			get
			{
				return this.a.e();
			}
		}

		// Token: 0x04000168 RID: 360
		private ai a;
	}
}
