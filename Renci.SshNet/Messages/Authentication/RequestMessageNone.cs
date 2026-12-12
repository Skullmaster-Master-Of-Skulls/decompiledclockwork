using System;

namespace Renci.SshNet.Messages.Authentication
{
	/// <summary>
	/// Represents "none" SSH_MSG_USERAUTH_REQUEST message.
	/// </summary>
	// Token: 0x020000C8 RID: 200
	internal class RequestMessageNone : RequestMessage
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Messages.Authentication.RequestMessagePassword" /> class.
		/// </summary>
		/// <param name="serviceName">Name of the service.</param>
		/// <param name="username">Authentication username.</param>
		// Token: 0x060008FA RID: 2298 RVA: 0x0001F6A0 File Offset: 0x0001D8A0
		public RequestMessageNone(ServiceName serviceName, string username)
			: base(serviceName, username, "none")
		{
		}
	}
}
