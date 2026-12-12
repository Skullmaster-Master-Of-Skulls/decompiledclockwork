using System;
using System.Xml;
using Renci.SshNet.NetConf;

namespace Renci.SshNet
{
	/// <summary>
	/// Contains operation for working with NetConf server.
	/// </summary>
	// Token: 0x02000027 RID: 39
	public class NetConfClient : BaseClient
	{
		/// <summary>
		/// Gets or sets the operation timeout.
		/// </summary>
		/// <value>
		/// The timeout to wait until an operation completes. The default value is negative
		/// one (-1) milliseconds, which indicates an infinite time-out period.
		/// </value>
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001FD RID: 509 RVA: 0x000077B3 File Offset: 0x000059B3
		// (set) Token: 0x060001FE RID: 510 RVA: 0x000077BB File Offset: 0x000059BB
		public TimeSpan OperationTimeout { get; set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.SftpClient" /> class.
		/// </summary>
		/// <param name="connectionInfo">The connection info.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="connectionInfo" /> is <c>null</c>.</exception>
		// Token: 0x060001FF RID: 511 RVA: 0x000077C4 File Offset: 0x000059C4
		public NetConfClient(ConnectionInfo connectionInfo)
			: this(connectionInfo, false)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.SftpClient" /> class.
		/// </summary>
		/// <param name="host">Connection host.</param>
		/// <param name="port">Connection port.</param>
		/// <param name="username">Authentication username.</param>
		/// <param name="password">Authentication password.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="password" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="host" /> is invalid, or <paramref name="username" /> is <c>null</c> or contains only whitespace characters.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="port" /> is not within <see cref="F:System.Net.IPEndPoint.MinPort" /> and <see cref="F:System.Net.IPEndPoint.MaxPort" />.</exception>
		// Token: 0x06000200 RID: 512 RVA: 0x000077CE File Offset: 0x000059CE
		public NetConfClient(string host, int port, string username, string password)
			: this(new PasswordConnectionInfo(host, port, username, password), true)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.SftpClient" /> class.
		/// </summary>
		/// <param name="host">Connection host.</param>
		/// <param name="username">Authentication username.</param>
		/// <param name="password">Authentication password.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="password" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="host" /> is invalid, or <paramref name="username" /> is <c>null</c> or contains only whitespace characters.</exception>
		// Token: 0x06000201 RID: 513 RVA: 0x000077E1 File Offset: 0x000059E1
		public NetConfClient(string host, string username, string password)
			: this(host, ConnectionInfo.DefaultPort, username, password)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.SftpClient" /> class.
		/// </summary>
		/// <param name="host">Connection host.</param>
		/// <param name="port">Connection port.</param>
		/// <param name="username">Authentication username.</param>
		/// <param name="keyFiles">Authentication private key file(s) .</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="keyFiles" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="host" /> is invalid, -or- <paramref name="username" /> is <c>null</c> or contains only whitespace characters.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="port" /> is not within <see cref="F:System.Net.IPEndPoint.MinPort" /> and <see cref="F:System.Net.IPEndPoint.MaxPort" />.</exception>
		// Token: 0x06000202 RID: 514 RVA: 0x000077F1 File Offset: 0x000059F1
		public NetConfClient(string host, int port, string username, params PrivateKeyFile[] keyFiles)
			: this(new PrivateKeyConnectionInfo(host, port, username, keyFiles), true)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.SftpClient" /> class.
		/// </summary>
		/// <param name="host">Connection host.</param>
		/// <param name="username">Authentication username.</param>
		/// <param name="keyFiles">Authentication private key file(s) .</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="keyFiles" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="host" /> is invalid, -or- <paramref name="username" /> is <c>null</c> or contains only whitespace characters.</exception>
		// Token: 0x06000203 RID: 515 RVA: 0x00007804 File Offset: 0x00005A04
		public NetConfClient(string host, string username, params PrivateKeyFile[] keyFiles)
			: this(host, ConnectionInfo.DefaultPort, username, keyFiles)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.NetConfClient" /> class.
		/// </summary>
		/// <param name="connectionInfo">The connection info.</param>
		/// <param name="ownsConnectionInfo">Specified whether this instance owns the connection info.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="connectionInfo" /> is <c>null</c>.</exception>
		/// <remarks>
		/// If <paramref name="ownsConnectionInfo" /> is <c>true</c>, then the
		/// connection info will be disposed when this instance is disposed.
		/// </remarks>
		// Token: 0x06000204 RID: 516 RVA: 0x00007814 File Offset: 0x00005A14
		private NetConfClient(ConnectionInfo connectionInfo, bool ownsConnectionInfo)
			: this(connectionInfo, ownsConnectionInfo, new ServiceFactory())
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.NetConfClient" /> class.
		/// </summary>
		/// <param name="connectionInfo">The connection info.</param>
		/// <param name="ownsConnectionInfo">Specified whether this instance owns the connection info.</param>
		/// <param name="serviceFactory">The factory to use for creating new services.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="connectionInfo" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="serviceFactory" /> is <c>null</c>.</exception>
		/// <remarks>
		/// If <paramref name="ownsConnectionInfo" /> is <c>true</c>, then the
		/// connection info will be disposed when this instance is disposed.
		/// </remarks>
		// Token: 0x06000205 RID: 517 RVA: 0x00007823 File Offset: 0x00005A23
		internal NetConfClient(ConnectionInfo connectionInfo, bool ownsConnectionInfo, IServiceFactory serviceFactory)
			: base(connectionInfo, ownsConnectionInfo, serviceFactory)
		{
			this.OperationTimeout = Renci.SshNet.Session.InfiniteTimeSpan;
			this.AutomaticMessageIdHandling = true;
		}

		/// <summary>
		/// Gets the NetConf server capabilities.
		/// </summary>
		/// <value>
		/// The NetConf server capabilities.
		/// </value>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000206 RID: 518 RVA: 0x00007840 File Offset: 0x00005A40
		public XmlDocument ServerCapabilities
		{
			get
			{
				return this._netConfSession.ServerCapabilities;
			}
		}

		/// <summary>
		/// Gets the NetConf client capabilities.
		/// </summary>
		/// <value>
		/// The NetConf client capabilities.
		/// </value>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000784D File Offset: 0x00005A4D
		public XmlDocument ClientCapabilities
		{
			get
			{
				return this._netConfSession.ClientCapabilities;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether automatic message id handling is
		/// enabled.
		/// </summary>
		/// <value>
		/// <c>true</c> if automatic message id handling is enabled; otherwise, <c>false</c>.
		/// The default value is <c>true</c>.
		/// </value>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0000785A File Offset: 0x00005A5A
		// (set) Token: 0x06000209 RID: 521 RVA: 0x00007862 File Offset: 0x00005A62
		public bool AutomaticMessageIdHandling { get; set; }

		/// <summary>
		/// Sends the receive RPC.
		/// </summary>
		/// <param name="rpc">The RPC.</param>
		/// <returns>Reply message to RPC request</returns>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		// Token: 0x0600020A RID: 522 RVA: 0x0000786B File Offset: 0x00005A6B
		public XmlDocument SendReceiveRpc(XmlDocument rpc)
		{
			return this._netConfSession.SendReceiveRpc(rpc, this.AutomaticMessageIdHandling);
		}

		/// <summary>
		/// Sends the receive RPC.
		/// </summary>
		/// <param name="xml">The XML.</param>
		/// <returns>Reply message to RPC request</returns>
		// Token: 0x0600020B RID: 523 RVA: 0x00007880 File Offset: 0x00005A80
		public XmlDocument SendReceiveRpc(string xml)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(xml);
			return this.SendReceiveRpc(xmlDocument);
		}

		/// <summary>
		/// Sends the close RPC.
		/// </summary>
		/// <returns>Reply message to closing RPC request</returns>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		// Token: 0x0600020C RID: 524 RVA: 0x000078A4 File Offset: 0x00005AA4
		public XmlDocument SendCloseRpc()
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml("<?xml version=\"1.0\" encoding=\"UTF-8\"?><rpc message-id=\"6666\" xmlns=\"urn:ietf:params:xml:ns:netconf:base:1.0\"><close-session/></rpc>");
			return this._netConfSession.SendReceiveRpc(xmlDocument, this.AutomaticMessageIdHandling);
		}

		/// <summary>
		/// Called when client is connected to the server.
		/// </summary>
		// Token: 0x0600020D RID: 525 RVA: 0x000078D4 File Offset: 0x00005AD4
		protected override void OnConnected()
		{
			base.OnConnected();
			this._netConfSession = base.ServiceFactory.CreateNetConfSession(base.Session, this.OperationTimeout);
			this._netConfSession.Connect();
		}

		/// <summary>
		/// Called when client is disconnecting from the server.
		/// </summary>
		// Token: 0x0600020E RID: 526 RVA: 0x00007904 File Offset: 0x00005B04
		protected override void OnDisconnecting()
		{
			base.OnDisconnecting();
			this._netConfSession.Disconnect();
		}

		/// <summary>
		/// Releases unmanaged and - optionally - managed resources
		/// </summary>
		/// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
		// Token: 0x0600020F RID: 527 RVA: 0x00007917 File Offset: 0x00005B17
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing && this._netConfSession != null)
			{
				this._netConfSession.Dispose();
				this._netConfSession = null;
			}
		}

		/// <summary>
		/// Holds <see cref="T:Renci.SshNet.NetConf.INetConfSession" /> instance that used to communicate to the server
		/// </summary>
		// Token: 0x0400008E RID: 142
		private INetConfSession _netConfSession;
	}
}
