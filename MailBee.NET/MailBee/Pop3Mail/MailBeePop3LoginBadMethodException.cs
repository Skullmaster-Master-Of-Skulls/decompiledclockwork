using System;
using System.Runtime.Serialization;
using a;

namespace MailBee.Pop3Mail
{
	/// <summary>
	/// The exception that is thrown when the POP3 server reports the given SASL authentication
	/// method is not supported and use of another authentication methods is not allowed by the
	/// application.
	/// <seealso cref="T:MailBee.AuthenticationMethods" />
	/// <seealso cref="T:MailBee.AuthenticationOptions" />
	/// <seealso cref="T:MailBee.Pop3Mail.MailBeePop3LoginBadCredentialsException" />
	/// </summary>
	/// <remarks>By default, if a particular SASL authentication method is not supported by the server,
	/// MailBee switches to the previous method listed in <i>authMethods</i> parameter of <see cref="M:MailBee.Pop3Mail.Pop3.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" /> method.
	/// If no more methods left, <see cref="T:MailBee.MailBeeLoginNoSupportedMethodsException" /> is thrown.
	/// However, if <see cref="F:MailBee.AuthenticationOptions.UseSingleMethodOnly" /> flag is set in
	/// <i>authOptions</i> parameter of <see cref="M:MailBee.Pop3Mail.Pop3.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" /> method, MailBee will not try other methods. Instead, if will immediately
	/// throw <see cref="T:MailBee.Pop3Mail.MailBeePop3LoginBadMethodException" />.
	/// <note>This exception does not indicate that authentication using the given method failed.
	/// Instead, it indicates the method itself is not supported by the server. When the method
	/// is supported but the authentication using this method fails (invalid account name/password),
	/// MailBee does not try another methods (there would be no sense if it did),
	/// and throws <see cref="T:MailBee.Pop3Mail.MailBeePop3LoginBadCredentialsException" />.</note>
	/// This exception may also occur if <see cref="P:MailBee.Global.FipsMode" /> is enabled and the given authentication method is not FIPS-compliant.
	/// </remarks>
	// Token: 0x02000584 RID: 1412
	[Serializable]
	public class MailBeePop3LoginBadMethodException : MailBeePop3LoginNegativeResponseException, IMailBeeLoginBadMethodException
	{
		// Token: 0x06002F51 RID: 12113 RVA: 0x000DFF60 File Offset: 0x000DEF60
		internal MailBeePop3LoginBadMethodException(int A_0, ai A_1, at A_2, AuthenticationMethods A_3)
			: base(A_0, A_1, A_2)
		{
			this.m_badMethod = A_3;
		}

		// Token: 0x06002F52 RID: 12114 RVA: 0x000DFF73 File Offset: 0x000DEF73
		protected MailBeePop3LoginBadMethodException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>
		/// Gets the authentication method which was rejected by the server.
		/// </summary>
		/// <value>A <see cref="T:MailBee.AuthenticationMethods" /> value having only a single bit set, which
		/// indicates the method which is requested by the application but not supported by the server.</value>
		/// <remarks>Although <see cref="T:MailBee.AuthenticationMethods" /> allows bitwise combination
		/// of its member values, the result returned by this property always contains a single
		/// member value indicating the specific method which was rejected.</remarks>
		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06002F53 RID: 12115 RVA: 0x000DFF7D File Offset: 0x000DEF7D
		public AuthenticationMethods BadMethod
		{
			get
			{
				return this.m_badMethod;
			}
		}

		// Token: 0x04002003 RID: 8195
		private AuthenticationMethods m_badMethod;
	}
}
