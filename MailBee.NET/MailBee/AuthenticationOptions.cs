using System;

namespace MailBee
{
	/// <summary>
	/// Provides flags for tuning the authentication process.
	/// <seealso cref="T:MailBee.AuthenticationMethods" />
	/// <seealso cref="M:MailBee.Pop3Mail.Pop3.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" />
	/// <seealso cref="M:MailBee.ImapMail.Imap.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)" />
	/// <seealso cref="P:MailBee.SmtpMail.SmtpServer.AuthMethods" />
	/// </summary>
	/// <remarks>
	/// <para>These flags affect how MailBee selects authentication methods for login process.</para>
	/// <para>By default, MailBee takes the list of the desired authentication methods (specified by
	/// <i>authMethods</i> parameter of <see cref="M:MailBee.Pop3Mail.Pop3.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)">Pop3.Login</see> method for <b>Pop3</b>,
	/// <i>authMethods</i> parameter of <see cref="M:MailBee.ImapMail.Imap.Login(System.String,System.String,System.String,System.String,MailBee.AuthenticationMethods,MailBee.AuthenticationOptions,MailBee.SaslMethod)">Imap.Login</see> method for <b>Imap</b>,
	/// or by <see cref="P:MailBee.SmtpMail.SmtpServer.AuthMethods">SmtpServer.AuthMethods</see> property for <b>Smtp</b>),
	/// filters out the methods not advertized by the server in its capabilities, and then
	/// tries the remained methods until compatible method is found. If such method was found, it's
	/// used for the authentication process. If not, an exception is thrown if exceptions are enabled.</para>
	/// <para>The flags in this enumeration allow the developer to change the default behavior of MailBee.
	/// </para>
	/// <para>The above means that the authentication process is actually two-step. First, the appropriate method is selected,
	/// then, it's tried. Most flags affect how the appropriate method is selected (i.e. the first step). <see cref="F:MailBee.AuthenticationOptions.DisableSimpleMethodAfterSecure" /> flag,
	/// however, affects what happens after the second step (what to do if the authentication fails).</para>
	/// </remarks>
	// Token: 0x02000018 RID: 24
	[Flags]
	public enum AuthenticationOptions
	{
		/// <summary>
		/// No flags set.
		/// </summary>
		// Token: 0x04000075 RID: 117
		None = 0,
		/// <summary>
		/// Force MailBee to try authentication methods regardless whether they are advertized by the server in its capabilities or not.
		/// </summary>
		// Token: 0x04000076 RID: 118
		TryUnsupportedMethods = 1,
		/// <summary>
		/// Force MailBee not to switch to other authentication methods if the best (most secure) of the desired methods
		/// is not supported by the server. Usually makes sense only if <see cref="F:MailBee.AuthenticationOptions.TryUnsupportedMethods" /> flag is set too because otherwise
		/// the possibly unsupported methods won't even be tried at all.
		/// </summary>
		// Token: 0x04000077 RID: 119
		UseSingleMethodOnly = 2,
		/// <summary>
		/// Force MailBee to try simple (i.e. non-secure) authentication methods before secure ones.
		/// In other words, MailBee will iterate through the list of desired methods in reverse order.
		/// This option is useful for communicating with mail servers which have errors
		/// in their secure authentication implementations.
		/// This flag is also set by default if <see cref="P:MailBee.Global.SafeMode" /> was <b>true</b>. However, if you would better
		/// prefer to use secure methods if possible, consider using <see cref="F:MailBee.AuthenticationOptions.DisableSimpleMethodAfterSecure" /> flag.
		/// </summary>
		// Token: 0x04000078 RID: 120
		PreferSimpleMethods = 4,
		/// <summary>
		/// If this flag is set, MailBee won't retry the login attempt with a simple method if the currently tried secure method failed
		/// the authentication. Set this flag if you require the client to always use secure authentication. Do not set this flag
		/// if the server has problems with its implementation of security algorithms (many servers advertize secure authentication capability
		/// but in fact do not implement it correctly). The flag has no effect if non-secure methods are not available (e.g. when IMAP server advertizes LOGINDISABLED
		/// or SMTP server advertizes nothing but NTLM), or if <see cref="F:MailBee.AuthenticationOptions.PreferSimpleMethods" /> flag is set (because the simple method would have already been tried to the moment),
		/// or if <see cref="F:MailBee.AuthenticationOptions.UseSingleMethodOnly" /> flag is set (because it assumes the highest level of security).
		/// </summary>
		// Token: 0x04000079 RID: 121
		DisableSimpleMethodAfterSecure = 8,
		/// <summary>
		/// If this flag is set, MailBee will use SSPI implementation of NTLM and GSSAPI methods. This implementation
		/// requires <b>UnmanagedCode</b> permission due to the need to access Windows API. If this flag is not set,
		/// MailBee will use <b>NegotiateStream</b> managed implementation and thus not require <b>UnmanagedCode</b> permission.
		/// Setting this flag sometimes helps with MS Exchange connectivity. Also, this flag has no effect for UWP and .NET Core apps as they can't work with <b>NegotiateStream</b>
		/// and SSPI implementation is used even if this flag is not set.
		/// </summary>
		// Token: 0x0400007A RID: 122
		PreferSspiOverNegotiateStream = 16,
		/// <summary>
		/// If this flag is set and no domain is specified (neither in account name nor in separate domain parameter),
		/// MailBee will use the local domain name for that. If not set, MailBee will use empty domain name in this case.
		/// This flag is only used with NTLM and GSSAPI authentication methods.
		/// </summary>
		// Token: 0x0400007B RID: 123
		UseLocalDomainAsDefault = 32,
		/// <summary>
		/// Set this flag if <b>Login</b> method must only change the internal state of the component to "logged in", no actual commands
		/// to the mail server will be sent. Useful when the login itself is performed with custom commands.
		/// </summary>
		// Token: 0x0400007C RID: 124
		BypassLoginProcedure = 64
	}
}
