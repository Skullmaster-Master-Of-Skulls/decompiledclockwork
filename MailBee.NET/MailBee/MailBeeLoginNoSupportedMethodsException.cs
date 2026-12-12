using System;
using System.Runtime.Serialization;
using a;

namespace MailBee
{
	/// <summary>
	/// The exception that is thrown when the authentication process cannot proceed, because
	/// no authentication methods allowed by the application for authentication are supported by
	/// the server.
	/// </summary>
	/// <remarks>If this exception occurs, the developer may consider to use <see cref="F:MailBee.AuthenticationMethods.Auto" />
	/// as a value of:
	/// <list type="bullet">
	/// <item><description><i>authMethods</i> parameter of <see cref="M:MailBee.Pop3Mail.Pop3.Connect(System.String,System.Int32,System.Boolean)" /> method (for POP3)</description></item>
	/// <item><description><i>authMethods</i> parameter of <see cref="M:MailBee.ImapMail.Imap.Connect(System.String,System.Int32,System.Net.Sockets.Socket,System.Net.EndPoint)" /> method (for IMAP4)</description></item>
	/// <item><description><see cref="P:MailBee.SmtpMail.SmtpServer.AuthMethods" /> property (for SMTP)</description></item>
	/// </list>
	/// This exception may also occur if the server supports only authentication methods based on the weak MD5 algorithm (like <see cref="F:MailBee.AuthenticationMethods.SaslCramMD5" />
	/// but the current system is FIPS-compliant and <see cref="P:MailBee.Global.FipsMode" /> is enabled. Such methods, even if they are supported by the server, will be ignored during authentication.
	/// </remarks>
	// Token: 0x0200006B RID: 107
	[Serializable]
	public class MailBeeLoginNoSupportedMethodsException : MailBeeLoginNotPossibleException
	{
		// Token: 0x060003A5 RID: 933 RVA: 0x00008FF5 File Offset: 0x00007FF5
		internal MailBeeLoginNoSupportedMethodsException(int A_0, ai A_1, AuthenticationMethods A_2, AuthenticationMethods A_3)
			: base(A_0, A_1)
		{
			this.m_requestedMethods = A_2;
			this.m_supportedMethods = A_3;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0000900E File Offset: 0x0000800E
		protected MailBeeLoginNoSupportedMethodsException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>
		/// Gets a set of authentication methods which were requested by the application
		/// as allowed for the login process.
		/// </summary>
		/// <value>An <see cref="T:MailBee.AuthenticationMethods" /> value containing bitwise combination
		/// of values of individual authentication methods allowed for the login process by the application.</value>
		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x00009018 File Offset: 0x00008018
		public AuthenticationMethods RequestedMethods
		{
			get
			{
				return this.m_requestedMethods;
			}
		}

		/// <summary>
		/// Gets a set of authentication methods which are supported by the server.
		/// </summary>
		/// <value>An <see cref="T:MailBee.AuthenticationMethods" /> value containing bitwise combination
		/// of values of individual authentication methods supported by the server.</value>
		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00009020 File Offset: 0x00008020
		public AuthenticationMethods SupportedMethods
		{
			get
			{
				return this.m_supportedMethods;
			}
		}

		// Token: 0x0400016C RID: 364
		private AuthenticationMethods m_requestedMethods;

		// Token: 0x0400016D RID: 365
		private AuthenticationMethods m_supportedMethods;
	}
}
