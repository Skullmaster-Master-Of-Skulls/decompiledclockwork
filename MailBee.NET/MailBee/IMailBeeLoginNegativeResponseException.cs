using System;

namespace MailBee
{
	/// <summary>
	/// When implemented by an exception class, indicates the server returned negative response
	/// during the authentication process, and the response data is available in text (i.e. string) form.
	/// </summary>
	// Token: 0x02000063 RID: 99
	public interface IMailBeeLoginNegativeResponseException : IMailBeeLoginException, IMailBeeNegativeTextResponseException
	{
	}
}
