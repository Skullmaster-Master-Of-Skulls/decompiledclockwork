using System;

namespace MailBee
{
	/// <summary>
	/// When implemented by an exception class, indicates the authentication failed
	/// due to use of incorrect account name and/or password.
	/// </summary>
	// Token: 0x02000065 RID: 101
	public interface IMailBeeLoginBadCredentialsException : IMailBeeLoginNegativeResponseException
	{
		/// <summary>
		/// Gets the account name which was used for the authentication.
		/// </summary>
		/// <value>The account name the authentication failed with.</value>
		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000393 RID: 915
		string AccountName { get; }

		/// <summary>
		/// Gets the account password which was used for the authentication.
		/// </summary>
		/// <value>The account password the authentication failed with.</value>
		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000394 RID: 916
		string Password { get; }
	}
}
