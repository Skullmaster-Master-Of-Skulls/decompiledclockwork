using System;

namespace MailBee
{
	/// <summary>
	/// When implemented by an exception class, indicates the server returned negative response
	/// during the authentication process because the requested authentication method is not available.
	/// </summary>
	/// <remarks>Such exception may also occur if <see cref="P:MailBee.Global.FipsMode" /> is enabled and the given authentication method is not FIPS-compliant.</remarks>
	// Token: 0x02000064 RID: 100
	public interface IMailBeeLoginBadMethodException : IMailBeeLoginNegativeResponseException
	{
		/// <summary>
		/// Gets the authentication method which was rejected by the server.
		/// </summary>
		/// <value>An <see cref="T:MailBee.AuthenticationMethods" /> value which corresponds to the authentication method
		/// which was rejected by the server because this method is either not supported or disabled.</value>
		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000392 RID: 914
		AuthenticationMethods BadMethod { get; }
	}
}
