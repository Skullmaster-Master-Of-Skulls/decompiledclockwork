using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Renci.SshNet.Common;
using Renci.SshNet.Messages.Transport;
using Renci.SshNet.NetConf;
using Renci.SshNet.Security;
using Renci.SshNet.Sftp;

namespace Renci.SshNet
{
	/// <summary>
	/// Basic factory for creating new services.
	/// </summary>
	// Token: 0x02000016 RID: 22
	internal class ServiceFactory : IServiceFactory
	{
		/// <summary>
		/// Creates a <see cref="T:Renci.SshNet.IClientAuthentication" />.
		/// </summary>
		/// <returns>
		/// A <see cref="T:Renci.SshNet.IClientAuthentication" />.
		/// </returns>
		// Token: 0x06000101 RID: 257 RVA: 0x00003D88 File Offset: 0x00001F88
		public IClientAuthentication CreateClientAuthentication()
		{
			return new ClientAuthentication();
		}

		/// <summary>
		/// Creates a new <see cref="T:Renci.SshNet.ISession" /> with the specified <see cref="T:Renci.SshNet.ConnectionInfo" />.
		/// </summary>
		/// <param name="connectionInfo">The <see cref="T:Renci.SshNet.ConnectionInfo" /> to use for creating a new session.</param>
		/// <returns>
		/// An <see cref="T:Renci.SshNet.ISession" /> for the specified <see cref="T:Renci.SshNet.ConnectionInfo" />.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="connectionInfo" /> is <c>null</c>.</exception>
		// Token: 0x06000102 RID: 258 RVA: 0x00003D8F File Offset: 0x00001F8F
		public ISession CreateSession(ConnectionInfo connectionInfo)
		{
			return new Session(connectionInfo, this);
		}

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
		// Token: 0x06000103 RID: 259 RVA: 0x00003D98 File Offset: 0x00001F98
		public ISftpSession CreateSftpSession(ISession session, TimeSpan operationTimeout, Encoding encoding)
		{
			return new SftpSession(session, operationTimeout, encoding);
		}

		/// <summary>
		/// Create a new <see cref="T:Renci.SshNet.Common.PipeStream" />.
		/// </summary>
		/// <returns>
		/// A <see cref="T:Renci.SshNet.Common.PipeStream" />.
		/// </returns>
		// Token: 0x06000104 RID: 260 RVA: 0x00003DA2 File Offset: 0x00001FA2
		public PipeStream CreatePipeStream()
		{
			return new PipeStream();
		}

		/// <summary>
		/// Negotiates a key exchange algorithm, and creates a <see cref="T:Renci.SshNet.Security.IKeyExchange" /> for the negotiated
		/// algorithm.
		/// </summary>
		/// <param name="clientAlgorithms">A <see cref="T:System.Collections.Generic.IDictionary`2" /> of the key exchange algorithms supported by the client where key is the name of the algorithm, and value is the type implementing this algorithm.</param>
		/// <param name="serverAlgorithms">The names of the key exchange algorithms supported by the SSH server.</param>
		/// <returns>
		/// A <see cref="T:Renci.SshNet.Security.IKeyExchange" /> that was negotiated between client and server.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="clientAlgorithms" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="serverAlgorithms" /> is <c>null</c>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">No key exchange algorithms are supported by both client and server.</exception>
		// Token: 0x06000105 RID: 261 RVA: 0x00003DAC File Offset: 0x00001FAC
		public IKeyExchange CreateKeyExchange(IDictionary<string, Type> clientAlgorithms, string[] serverAlgorithms)
		{
			if (clientAlgorithms == null)
			{
				throw new ArgumentNullException("clientAlgorithms");
			}
			if (serverAlgorithms == null)
			{
				throw new ArgumentNullException("serverAlgorithms");
			}
			Type type = (from c in clientAlgorithms
				from s in serverAlgorithms
				where s == c.Key
				select c.Value).FirstOrDefault<Type>();
			if (type == null)
			{
				throw new SshConnectionException("Failed to negotiate key exchange algorithm.", DisconnectReason.KeyExchangeFailed);
			}
			return type.CreateInstance<IKeyExchange>();
		}

		/// <summary>
		/// Creates a new <see cref="T:Renci.SshNet.NetConf.INetConfSession" /> in a given <see cref="T:Renci.SshNet.ISession" />
		/// and with the specified operation timeout.
		/// </summary>
		/// <param name="session">The <see cref="T:Renci.SshNet.ISession" /> to create the <see cref="T:Renci.SshNet.NetConf.INetConfSession" /> in.</param>
		/// <param name="operationTimeout">The operation timeout.</param>
		/// <returns>
		/// An <see cref="T:Renci.SshNet.NetConf.INetConfSession" />.
		/// </returns>
		// Token: 0x06000106 RID: 262 RVA: 0x00003E7F File Offset: 0x0000207F
		public INetConfSession CreateNetConfSession(ISession session, TimeSpan operationTimeout)
		{
			return new NetConfSession(session, operationTimeout);
		}
	}
}
