using System;

namespace MailBee
{
	/// <summary>
	/// When implemented by an exception class, indicates that this exception is thrown when underlying Win32 function returns an error.
	/// </summary>
	/// <remarks>
	/// <para>Exceptions which implement <see cref="T:MailBee.IMailBeeWin32Exception" /> can only be thrown by those methods of
	/// MailBee.NET assembly which make calls to unmanaged code. Although the assembly itself
	/// does not contain any unmanaged code, it still needs to call some Win32 functions related to
	/// security: TLS/SSL functionality, certificates, and Integrated Windows version of NTLM authentication.</para>
	/// The developer can obtain Win32 error code from <see cref="P:MailBee.IMailBeeWin32Exception.NativeErrorCode" /> property.
	/// </remarks>
	// Token: 0x0200001F RID: 31
	public interface IMailBeeWin32Exception
	{
		/// <summary>
		/// The Win32 error code value returned by a function of Windows API.
		/// </summary>
		/// <value>An integer value representing the error code returned by a function of Windows API.</value>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000102 RID: 258
		int NativeErrorCode { get; }
	}
}
