using System;
using System.Collections.Generic;

namespace Renci.SshNet
{
	/// <summary>
	/// Base interface for authentication of a session using a given method.
	/// </summary>
	// Token: 0x0200000E RID: 14
	internal interface IAuthenticationMethod
	{
		/// <summary>
		/// Authenticates the specified session.
		/// </summary>
		/// <param name="session">The session to authenticate.</param>
		/// <returns>
		/// The result of the authentication process.
		/// </returns>
		// Token: 0x060000B7 RID: 183
		AuthenticationResult Authenticate(ISession session);

		/// <summary>
		/// Gets the list of allowed authentications.
		/// </summary>
		/// <value>
		/// The list of allowed authentications.
		/// </value>
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000B8 RID: 184
		IList<string> AllowedAuthentications { get; }

		/// <summary>
		/// Gets the name of the authentication method.
		/// </summary>
		/// <value>
		/// The name of the authentication method.
		/// </value>
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000B9 RID: 185
		string Name { get; }
	}
}
