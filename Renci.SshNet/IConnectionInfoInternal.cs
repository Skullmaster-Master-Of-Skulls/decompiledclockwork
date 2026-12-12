using System;
using System.Collections.Generic;
using Renci.SshNet.Messages.Authentication;

namespace Renci.SshNet
{
	// Token: 0x02000010 RID: 16
	internal interface IConnectionInfoInternal : IConnectionInfo
	{
		/// <summary>
		/// Signals that an authentication banner message was received from the server.
		/// </summary>
		/// <param name="sender">The session in which the banner message was received.</param>
		/// <param name="e">The banner message.{</param>
		// Token: 0x060000BB RID: 187
		void UserAuthenticationBannerReceived(object sender, MessageEventArgs<BannerMessage> e);

		/// <summary>
		/// Gets the supported authentication methods for this connection.
		/// </summary>
		/// <value>
		/// The supported authentication methods for this connection.
		/// </value>
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000BC RID: 188
		IList<IAuthenticationMethod> AuthenticationMethods { get; }

		/// <summary>
		/// Creates a <see cref="T:Renci.SshNet.NoneAuthenticationMethod" /> for the credentials represented
		/// by the current <see cref="T:Renci.SshNet.IConnectionInfo" />.
		/// </summary>
		/// <returns>
		/// A <see cref="T:Renci.SshNet.NoneAuthenticationMethod" /> for the credentials represented by the
		/// current <see cref="T:Renci.SshNet.IConnectionInfo" />.
		/// </returns>
		// Token: 0x060000BD RID: 189
		IAuthenticationMethod CreateNoneAuthenticationMethod();
	}
}
