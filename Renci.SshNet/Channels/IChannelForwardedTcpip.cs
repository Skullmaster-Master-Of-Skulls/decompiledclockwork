using System;
using System.Net;
using Renci.SshNet.Common;

namespace Renci.SshNet.Channels
{
	/// <summary>
	/// A "forwarded-tcpip" SSH channel.
	/// </summary>
	// Token: 0x0200010B RID: 267
	internal interface IChannelForwardedTcpip : IDisposable
	{
		/// <summary>
		/// Occurs when an exception is thrown while processing channel messages.
		/// </summary>
		// Token: 0x14000050 RID: 80
		// (add) Token: 0x06000B5C RID: 2908
		// (remove) Token: 0x06000B5D RID: 2909
		event EventHandler<ExceptionEventArgs> Exception;

		/// <summary>
		/// Binds the channel to the specified endpoint.
		/// </summary>
		/// <param name="remoteEndpoint">The endpoint to connect to.</param>
		/// <param name="forwardedPort">The forwarded port for which the channel is opened.</param>
		// Token: 0x06000B5E RID: 2910
		void Bind(IPEndPoint remoteEndpoint, IForwardedPort forwardedPort);

		/// <summary>
		/// Closes the channel.
		/// </summary>
		// Token: 0x06000B5F RID: 2911
		void Close();
	}
}
