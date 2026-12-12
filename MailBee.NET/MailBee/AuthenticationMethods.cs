using System;

namespace MailBee
{
	/// <summary>
	/// Provides authentication methods to be used for logging in the user account on the server.
	/// <seealso cref="T:MailBee.AuthenticationOptions" />
	/// <seealso cref="M:MailBee.Pop3Mail.Pop3.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" />
	/// <seealso cref="M:MailBee.ImapMail.Imap.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" />
	/// <seealso cref="P:MailBee.SmtpMail.SmtpServer.AuthMethods" />
	/// <seealso cref="P:MailBee.SmtpMail.SmtpServer.AuthPopBeforeSmtp" />
	/// </summary>
	/// <remarks>
	/// <para>A SASL method can be used with all protocols (SMTP, POP3, IMAP) provided that the server supports the given method.
	/// Non-SASL methods are protocol-specific.</para>
	/// <para>You can implement your own authentication methods. See <see cref="T:MailBee.SaslMethod" /> topic for details.</para>
	/// <note>When the application is a web application which operates under context of anonymous user,
	/// Integrated Windows Authentication will use the context of this anonymous user (which most likely doesn't have an account
	/// on the mail server). Thus, using Integrated Windows Authentication does not make sense for web apps operating under anonymous
	/// user account (Internet Guest User).</note>
	/// </remarks>
	// Token: 0x02000017 RID: 23
	[Flags]
	public enum AuthenticationMethods
	{
		/// <summary>
		/// No authentication. Sometimes used with <see cref="T:MailBee.SmtpMail.Smtp" /> when the server allows relay for anonymous senders.
		/// </summary>
		// Token: 0x04000066 RID: 102
		None = 0,
		/// <summary>
		/// Standard authentication. Passwords are transmitted as clear-text. Not supported by SMTP servers.
		/// </summary>
		// Token: 0x04000067 RID: 103
		Regular = 1,
		/// <summary>
		/// Secure APOP authentication. Supported by many POP3 servers but cannot be used
		/// with other servers like SMTP because APOP is POP3-specific. Disabled when <see cref="P:MailBee.Global.FipsMode" /> is enabled.
		/// </summary>
		// Token: 0x04000068 RID: 104
		Apop = 2,
		/// <summary>
		/// A custom SASL authentication method implemented by the developer.
		/// </summary>
		// Token: 0x04000069 RID: 105
		SaslUserDefined = 4,
		/// <summary>
		/// SASL LOGIN authentication. Not secure but widely supported. Passwords are transmitted as Base64 strings.
		/// Note for IMAP users: this is AUTHENTICATE LOGIN command, not just LOGIN command (which corresponds to <see cref="F:MailBee.AuthenticationMethods.Regular" /> method).
		/// </summary>
		// Token: 0x0400006A RID: 106
		SaslLogin = 8,
		/// <summary>
		/// SASL PLAIN authentication. Not secure but widely supported. Passwords are transmitted as Base64 strings.
		/// </summary>
		// Token: 0x0400006B RID: 107
		SaslPlain = 16,
		/// <summary>
		/// Secure SASL CRAM-MD5 authentication. Might not be supported by particular server implementations. Disabled when <see cref="P:MailBee.Global.FipsMode" /> is enabled.
		/// </summary>
		// Token: 0x0400006C RID: 108
		SaslCramMD5 = 32,
		/// <summary>
		/// Secure SASL DIGEST-MD5 authentication. Might not be supported by particular server implementations. Disabled when <see cref="P:MailBee.Global.FipsMode" /> is enabled.
		/// </summary>
		// Token: 0x0400006D RID: 109
		SaslDigestMD5 = 64,
		/// <summary>
		/// Secure SASL NTLM authentication (also known as Secure Password Authentication - SPA). In Windows domain environment
		/// such as Active Directory, can also be used to authenticate the current Windows user
		/// (in this case, the developer should pass a null reference (<b>Nothing</b> in Visual Basic) as
		/// <i>accountName</i> and <i>password</i> values). Might not be supported by particular server implementations. May not work in UWP apps, consider GSSAPI instead.
		/// See remarks section for futher details regarding Integrated Windows Authentication.
		/// </summary>
		// Token: 0x0400006E RID: 110
		SaslNtlm = 128,
		/// <summary>
		/// Secure SASL MSN authentication (equivalent to NTLM). Not widely supported nowadays.
		/// </summary>
		// Token: 0x0400006F RID: 111
		SaslMsn = 256,
		/// <summary>
		/// Secure SASL GSSAPI authentication (through Kerberos or NTLM). Like <see cref="F:MailBee.AuthenticationMethods.SaslNtlm" />, supports
		/// Integrated Windows Authentication mode. The internal implementation (Kerberos or NTLM) is selected upon
		/// whether <i>targetName</i> of <b>Login</b> method is an empty string or not (for SMTP case,
		/// <see cref="P:MailBee.SmtpMail.SmtpServer.TargetName" />). Empty string denotes NTLM, all
		/// other values (including a null reference) denote Kerberos. Also, the underlying implementation
		/// downgrades to NTLM from Kerberos if <i>targetName</i> is not empty but not valid (denotes non-existent SPN).
		/// </summary>
		// Token: 0x04000070 RID: 112
		SaslGssApi = 512,
		/// <summary>
		/// OAuth v1.0 authentication (widely used by Google in the past). It's a password-only authentication.
		/// To create a key to be supplied as the OAuth password, use <see cref="T:MailBee.OAuth" /> class.
		/// As the OAuth account name, specify a null reference (<b>Nothing</b> in Visual Basic).
		/// Note that if you supplied both the password and the account name when logging in,
		/// MailBee will exclude OAuth from the set of authentication methods to be tried unless <see cref="F:MailBee.AuthenticationMethods.SaslOAuth" /> is the only method listed in this set.
		/// This is because OAuth is not compatible with other authentication methods which require a login and a password, not a "key". You can, however, specify non-null account name if you
		/// explicitly specified <see cref="F:MailBee.AuthenticationMethods.SaslOAuth" /> method to be used for login. This account name can be any string, it won't be used during the login process itself
		/// (because it uses only the password) but it will be displayed in the log file in place of the account name.
		/// </summary>
		// Token: 0x04000071 RID: 113
		SaslOAuth = 1024,
		/// <summary>
		/// OAuth v2.0 authentication. A newer and recommended version of OAuth. All MailBee-specific details (listed above in <see cref="F:MailBee.AuthenticationMethods.SaslOAuth" /> description) are valid for this method as well. 
		/// </summary>
		// Token: 0x04000072 RID: 114
		SaslOAuth2 = 2048,
		/// <summary>
		/// Tells MailBee to automatically select the best supported authentication method and downgrade
		/// to insecure methods if secure methods are not supported by the server. This behavior can be changed with
		/// <see cref="T:MailBee.AuthenticationOptions" /> flags.
		/// </summary>
		// Token: 0x04000073 RID: 115
		Auto = 4095
	}
}
