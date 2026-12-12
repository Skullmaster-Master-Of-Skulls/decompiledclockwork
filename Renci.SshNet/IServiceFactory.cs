using System;
using System.Collections.Generic;
using System.Text;
using Renci.SshNet.Common;
using Renci.SshNet.NetConf;
using Renci.SshNet.Security;
using Renci.SshNet.Sftp;

namespace Renci.SshNet
{
	/// <summary>
	/// Factory for creating new services.
	/// </summary>
	// Token: 0x02000013 RID: 19
	internal interface IServiceFactory
	{
		// Token: 0x060000C6 RID: 198
		IClientAuthentication CreateClientAuthentication();

		/// <summary>
		/// Creates a new <see cref="T:Renci.SshNet.ISession" /> with the specified <see cref="T:Renci.SshNet.ConnectionInfo" />.
		/// </summary>
		/// <param name="connectionInfo">The <see cref="T:Renci.SshNet.ConnectionInfo" /> to use for creating a new session.</param>
		/// <returns>
		/// An <see cref="T:Renci.SshNet.ISession" /> for the specified <see cref="T:Renci.SshNet.ConnectionInfo" />.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="connectionInfo" /> is <c>null</c>.</exception>
		// Token: 0x060000C7 RID: 199
		ISession CreateSession(ConnectionInfo connectionInfo);

		/// <summary>
		/// Creates a new <see cref="T:Renci.SshNet.Sftp.ISftpSession" /> in a given <see cref="T:Renci.SshNet.ISession" /> and with
		/// the specified operation timeout and encoding.
		/// </summary>
		/// <param name="session">The <see cref="T:Renci.SshNet.ISession" /> to create the <see cref="T:Renci.SshNet.Sftp.ISftpSession" /> in.</param>
		/// <param name="operationTimeout">The operation timeout.</param>
		/// <param name="encoding">The encoding.</param>
		/// <returns>
		/// An <see cref="T:Renci.SshNet.Sftp.ISftpSession" />.
		/// </returns>
		// Token: 0x060000C8 RID: 200
		ISftpSession CreateSftpSession(ISession session, TimeSpan operationTimeout, Encoding encoding);

		/// <summary>
		/// Create a new <see cref="T:Renci.SshNet.Common.PipeStream" />.
		/// </summary>
		/// <returns>
		/// A <see cref="T:Renci.SshNet.Common.PipeStream" />.
		/// </returns>
		// Token: 0x060000C9 RID: 201
		PipeStream CreatePipeStream();

		/// <summary>
		/// Negotiates a key exchange algorithm, and creates a <see cref="T:Renci.SshNet.Security.IKeyExchange" /> for the negotiated
		/// algorithm.
		/// </summary>
		/// <param name="clientAlgorithms">A <see cref="T:System.Collections.Generic.IDictionary`2" /> of the key exchange algorithms supported by the client where the key is the name of the algorithm, and the value is the type implementing this algorithm.</param>
		/// <param name="serverAlgorithms">The names of the key exchange algorithms supported by the SSH server.</param>
		/// <returns>
		/// A <see cref="T:Renci.SshNet.Security.IKeyExchange" /> that was negotiated between client and server.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="clientAlgorithms" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="serverAlgorithms" /> is <c>null</c>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">No key exchange algorithm is supported by both client and server.</exception>
		// Token: 0x060000CA RID: 202
		IKeyExchange CreateKeyExchange(IDictionary<string, Type> clientAlgorithms, string[] serverAlgorithms);

		/// <summary>
		/// Creates a new <see cref="T:Renci.SshNet.NetConf.INetConfSession" /> in a given <see cref="T:Renci.SshNet.ISession" />
		/// and with the specified operation timeout.
		/// </summary>
		/// <param name="session">The <see cref="T:Renci.SshNet.ISession" /> to create the <see cref="T:Renci.SshNet.NetConf.INetConfSession" /> in.</param>
		/// <param name="operationTimeout">The operation timeout.</param>
		/// <returns>
		/// An <see cref="T:Renci.SshNet.NetConf.INetConfSession" />.
		/// </returns>
		// Token: 0x060000CB RID: 203
		INetConfSession CreateNetConfSession(ISession session, TimeSpan operationTimeout);
	}
}
