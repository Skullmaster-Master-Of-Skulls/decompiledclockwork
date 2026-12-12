using System;
using System.Runtime.Serialization;
using a;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// The exception that is thrown when the SMTP server reports the given ESMTP SASL authentication
	/// method is not supported and use of another authentication methods is not allowed by the
	/// application.
	/// <seealso cref="T:MailBee.AuthenticationMethods" />
	/// <seealso cref="T:MailBee.AuthenticationOptions" />
	/// <seealso cref="T:MailBee.SmtpMail.MailBeeSmtpLoginBadCredentialsException" />
	/// </summary>
	/// <remarks>By default, if a particular ESMTP SASL authentication method is not supported by the server,
	/// MailBee switches to the previous method listed in <see cref="P:MailBee.SmtpMail.SmtpServer.AuthMethods" /> property value.
	/// If no more methods left, <see cref="T:MailBee.MailBeeLoginNoSupportedMethodsException" /> is thrown.
	/// However, if <see cref="F:MailBee.AuthenticationOptions.UseSingleMethodOnly" /> flag is set in
	/// <see cref="P:MailBee.SmtpMail.SmtpServer.AuthOptions" /> property value, MailBee will not try other methods. Instead, if will immediately
	/// throw <see cref="T:MailBee.SmtpMail.MailBeeSmtpLoginBadMethodException" />.
	/// <note>This exception does not indicate that authentication using the given method failed.
	/// Instead, it indicates the method itself is not supported by the server. When the method
	/// is supported but the authentication using this method fails (invalid account name/password),
	/// MailBee does not try another methods (there would be no sense if it did),
	/// and throws <see cref="T:MailBee.SmtpMail.MailBeeSmtpLoginBadCredentialsException" />.</note>
	/// This exception may also occur if <see cref="P:MailBee.Global.FipsMode" /> is enabled and the given authentication method is not FIPS-compliant.
	/// </remarks>
	// Token: 0x02000160 RID: 352
	[Serializable]
	public class MailBeeSmtpLoginBadMethodException : MailBeeSmtpLoginNegativeResponseException, IMailBeeLoginBadMethodException
	{
		// Token: 0x06000C25 RID: 3109 RVA: 0x0003193F File Offset: 0x0003093F
		internal MailBeeSmtpLoginBadMethodException(int A_0, ai A_1, at A_2, AuthenticationMethods A_3)
			: base(A_0, A_1, A_2)
		{
			this.m_badMethod = A_3;
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x00031952 File Offset: 0x00030952
		protected MailBeeSmtpLoginBadMethodException(SerializationInfo info, StreamingContext context)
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
		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x0003195C File Offset: 0x0003095C
		public AuthenticationMethods BadMethod
		{
			get
			{
				return this.m_badMethod;
			}
		}

		// Token: 0x0400088B RID: 2187
		private AuthenticationMethods m_badMethod;
	}
}
