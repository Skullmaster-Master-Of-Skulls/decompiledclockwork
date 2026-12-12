using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Renci.SshNet.Common;

namespace Renci.SshNet
{
	/// <summary>
	/// Provides client connection to SSH server.
	/// </summary>
	// Token: 0x0200002D RID: 45
	public class SshClient : BaseClient
	{
		/// <summary>
		/// Gets the list of forwarded ports.
		/// </summary>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000363 RID: 867 RVA: 0x0000D2F0 File Offset: 0x0000B4F0
		public IEnumerable<ForwardedPort> ForwardedPorts
		{
			get
			{
				return this._forwardedPorts.AsReadOnly();
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.SshClient" /> class.
		/// </summary>
		/// <param name="connectionInfo">The connection info.</param>
		/// <example>
		///     <code source="..\..\src\Renci.SshNet.Tests\Classes\PasswordConnectionInfoTest.cs" region="Example PasswordConnectionInfo" language="C#" title="Connect using PasswordConnectionInfo object" />
		///     <code source="..\..\src\Renci.SshNet.Tests\Classes\PasswordConnectionInfoTest.cs" region="Example PasswordConnectionInfo PasswordExpired" language="C#" title="Connect using PasswordConnectionInfo object with passwod change option" />
		///     <code source="..\..\src\Renci.SshNet.Tests\Classes\PrivateKeyConnectionInfoTest.cs" region="Example PrivateKeyConnectionInfo PrivateKeyFile" language="C#" title="Connect using PrivateKeyConnectionInfo" />
		///     <code source="..\..\src\Renci.SshNet.Tests\Classes\SshClientTest.cs" region="Example SshClient Connect Timeout" language="C#" title="Specify connection timeout when connecting" />
		/// </example>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="connectionInfo" /> is <c>null</c>.</exception>
		// Token: 0x06000364 RID: 868 RVA: 0x0000D2FD File Offset: 0x0000B4FD
		public SshClient(ConnectionInfo connectionInfo)
			: this(connectionInfo, false)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.SshClient" /> class.
		/// </summary>
		/// <param name="host">Connection host.</param>
		/// <param name="port">Connection port.</param>
		/// <param name="username">Authentication username.</param>
		/// <param name="password">Authentication password.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="password" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="host" /> is invalid, or <paramref name="username" /> is <c>null</c> or contains only whitespace characters.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="port" /> is not within <see cref="F:System.Net.IPEndPoint.MinPort" /> and <see cref="F:System.Net.IPEndPoint.MaxPort" />.</exception>
		// Token: 0x06000365 RID: 869 RVA: 0x0000D307 File Offset: 0x0000B507
		public SshClient(string host, int port, string username, string password)
			: this(new PasswordConnectionInfo(host, port, username, password), true)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.SshClient" /> class.
		/// </summary>
		/// <param name="host">Connection host.</param>
		/// <param name="username">Authentication username.</param>
		/// <param name="password">Authentication password.</param>
		/// <example>
		///     <code source="..\..\src\Renci.SshNet.Tests\Classes\SshClientTest.cs" region="Example SshClient(host, username) Connect" language="C#" title="Connect using username and password" />
		/// </example>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="password" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="host" /> is invalid, or <paramref name="username" /> is <c>null</c> or contains only whitespace characters.</exception>
		// Token: 0x06000366 RID: 870 RVA: 0x0000D31A File Offset: 0x0000B51A
		public SshClient(string host, string username, string password)
			: this(host, ConnectionInfo.DefaultPort, username, password)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.SshClient" /> class.
		/// </summary>
		/// <param name="host">Connection host.</param>
		/// <param name="port">Connection port.</param>
		/// <param name="username">Authentication username.</param>
		/// <param name="keyFiles">Authentication private key file(s) .</param>
		/// <example>
		///     <code source="..\..\src\Renci.SshNet.Tests\Classes\SshClientTest.cs" region="Example SshClient(host, username) Connect PrivateKeyFile" language="C#" title="Connect using username and private key" />
		///     <code source="..\..\src\Renci.SshNet.Tests\Classes\SshClientTest.cs" region="Example SshClient(host, username) Connect PrivateKeyFile PassPhrase" language="C#" title="Connect using username and private key and pass phrase" />
		/// </example>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="keyFiles" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="host" /> is invalid, -or- <paramref name="username" /> is <c>null</c> or contains only whitespace characters.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="port" /> is not within <see cref="F:System.Net.IPEndPoint.MinPort" /> and <see cref="F:System.Net.IPEndPoint.MaxPort" />.</exception>
		// Token: 0x06000367 RID: 871 RVA: 0x0000D32A File Offset: 0x0000B52A
		public SshClient(string host, int port, string username, params PrivateKeyFile[] keyFiles)
			: this(new PrivateKeyConnectionInfo(host, port, username, keyFiles), true)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.SshClient" /> class.
		/// </summary>
		/// <param name="host">Connection host.</param>
		/// <param name="username">Authentication username.</param>
		/// <param name="keyFiles">Authentication private key file(s) .</param>
		/// <example>
		///     <code source="..\..\src\Renci.SshNet.Tests\Classes\SshClientTest.cs" region="Example SshClient(host, username) Connect PrivateKeyFile" language="C#" title="Connect using private key" />
		///     <code source="..\..\src\Renci.SshNet.Tests\Classes\SshClientTest.cs" region="Example SshClient(host, username) Connect PrivateKeyFile PassPhrase" language="C#" title="Connect using private key and pass phrase" />
		/// </example>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="keyFiles" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="host" /> is invalid, -or- <paramref name="username" /> is <c>null</c> or contains only whitespace characters.</exception>
		// Token: 0x06000368 RID: 872 RVA: 0x0000D33D File Offset: 0x0000B53D
		public SshClient(string host, string username, params PrivateKeyFile[] keyFiles)
			: this(host, ConnectionInfo.DefaultPort, username, keyFiles)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.SshClient" /> class.
		/// </summary>
		/// <param name="connectionInfo">The connection info.</param>
		/// <param name="ownsConnectionInfo">Specified whether this instance owns the connection info.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="connectionInfo" /> is <c>null</c>.</exception>
		/// <remarks>
		/// If <paramref name="ownsConnectionInfo" /> is <c>true</c>, then the
		/// connection info will be disposed when this instance is disposed.
		/// </remarks>
		// Token: 0x06000369 RID: 873 RVA: 0x0000D34D File Offset: 0x0000B54D
		private SshClient(ConnectionInfo connectionInfo, bool ownsConnectionInfo)
			: this(connectionInfo, ownsConnectionInfo, new ServiceFactory())
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.SshClient" /> class.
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
		// Token: 0x0600036A RID: 874 RVA: 0x0000D35C File Offset: 0x0000B55C
		internal SshClient(ConnectionInfo connectionInfo, bool ownsConnectionInfo, IServiceFactory serviceFactory)
			: base(connectionInfo, ownsConnectionInfo, serviceFactory)
		{
			this._forwardedPorts = new List<ForwardedPort>();
		}

		/// <summary>
		/// Called when client is disconnecting from the server.
		/// </summary>
		// Token: 0x0600036B RID: 875 RVA: 0x0000D374 File Offset: 0x0000B574
		protected override void OnDisconnecting()
		{
			base.OnDisconnecting();
			foreach (ForwardedPort forwardedPort in this._forwardedPorts)
			{
				forwardedPort.Stop();
			}
		}

		/// <summary>
		/// Adds the forwarded port.
		/// </summary>
		/// <param name="port">The port.</param>
		/// <example>
		///     <code source="..\..\src\Renci.SshNet.Tests\Classes\ForwardedPortRemoteTest.cs" region="Example SshClient AddForwardedPort Start Stop ForwardedPortRemote" language="C#" title="Remote port forwarding" />
		///     <code source="..\..\src\Renci.SshNet.Tests\Classes\ForwardedPortLocalTest.cs" region="Example SshClient AddForwardedPort Start Stop ForwardedPortLocal" language="C#" title="Local port forwarding" />
		/// </example>
		/// <exception cref="T:System.InvalidOperationException">Forwarded port is already added to a different client.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="port" /> is <c>null</c>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		// Token: 0x0600036C RID: 876 RVA: 0x0000D3CC File Offset: 0x0000B5CC
		public void AddForwardedPort(ForwardedPort port)
		{
			if (port == null)
			{
				throw new ArgumentNullException("port");
			}
			this.EnsureSessionIsOpen();
			this.AttachForwardedPort(port);
			this._forwardedPorts.Add(port);
		}

		/// <summary>
		/// Stops and removes the forwarded port from the list.
		/// </summary>
		/// <param name="port">Forwarded port.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="port" /> is <c>null</c>.</exception>
		// Token: 0x0600036D RID: 877 RVA: 0x0000D3F5 File Offset: 0x0000B5F5
		public void RemoveForwardedPort(ForwardedPort port)
		{
			if (port == null)
			{
				throw new ArgumentNullException("port");
			}
			port.Stop();
			SshClient.DetachForwardedPort(port);
			this._forwardedPorts.Remove(port);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0000D41E File Offset: 0x0000B61E
		private void AttachForwardedPort(ForwardedPort port)
		{
			if (port.Session != null && port.Session != base.Session)
			{
				throw new InvalidOperationException("Forwarded port is already added to a different client.");
			}
			port.Session = base.Session;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000D44D File Offset: 0x0000B64D
		private static void DetachForwardedPort(ForwardedPort port)
		{
			port.Session = null;
		}

		/// <summary>
		/// Creates the command to be executed.
		/// </summary>
		/// <param name="commandText">The command text.</param>
		/// <returns><see cref="T:Renci.SshNet.SshCommand" /> object.</returns>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		// Token: 0x06000370 RID: 880 RVA: 0x0000D456 File Offset: 0x0000B656
		public SshCommand CreateCommand(string commandText)
		{
			return this.CreateCommand(commandText, base.ConnectionInfo.Encoding);
		}

		/// <summary>
		/// Creates the command to be executed with specified encoding.
		/// </summary>
		/// <param name="commandText">The command text.</param>
		/// <param name="encoding">The encoding to use for results.</param>
		/// <returns><see cref="T:Renci.SshNet.SshCommand" /> object which uses specified encoding.</returns>
		/// <remarks>This method will change current default encoding.</remarks>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="commandText" /> or <paramref name="encoding" /> is <c>null</c>.</exception>
		// Token: 0x06000371 RID: 881 RVA: 0x0000D46A File Offset: 0x0000B66A
		public SshCommand CreateCommand(string commandText, Encoding encoding)
		{
			this.EnsureSessionIsOpen();
			base.ConnectionInfo.Encoding = encoding;
			return new SshCommand(base.Session, commandText, encoding);
		}

		/// <summary>
		/// Creates and executes the command.
		/// </summary>
		/// <param name="commandText">The command text.</param>
		/// <returns>Returns an instance of <see cref="T:Renci.SshNet.SshCommand" /> with execution results.</returns>
		/// <remarks>This method internally uses asynchronous calls.</remarks>
		/// <example>
		///     <code source="..\..\src\Renci.SshNet.Tests\Classes\SshCommandTest.cs" region="Example SshCommand RunCommand Result" language="C#" title="Running simple command" />
		///     <code source="..\..\src\Renci.SshNet.Tests\Classes\SshCommandTest.NET40.cs" region="Example SshCommand RunCommand Parallel" language="C#" title="Run many commands in parallel" />
		/// </example>
		/// <exception cref="T:System.ArgumentException">CommandText property is empty.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">Invalid Operation - An existing channel was used to execute this command.</exception>
		/// <exception cref="T:System.InvalidOperationException">Asynchronous operation is already in progress.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="commandText" /> is <c>null</c>.</exception>
		// Token: 0x06000372 RID: 882 RVA: 0x0000D48B File Offset: 0x0000B68B
		public SshCommand RunCommand(string commandText)
		{
			SshCommand sshCommand = this.CreateCommand(commandText);
			sshCommand.Execute();
			return sshCommand;
		}

		/// <summary>
		/// Creates the shell.
		/// </summary>
		/// <param name="input">The input.</param>
		/// <param name="output">The output.</param>
		/// <param name="extendedOutput">The extended output.</param>
		/// <param name="terminalName">Name of the terminal.</param>
		/// <param name="columns">The columns.</param>
		/// <param name="rows">The rows.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <param name="terminalModes">The terminal mode.</param>
		/// <param name="bufferSize">Size of the internal read buffer.</param>
		/// <returns>
		/// Returns a representation of a <see cref="T:Renci.SshNet.Shell" /> object.
		/// </returns>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		// Token: 0x06000373 RID: 883 RVA: 0x0000D49C File Offset: 0x0000B69C
		public Shell CreateShell(Stream input, Stream output, Stream extendedOutput, string terminalName, uint columns, uint rows, uint width, uint height, IDictionary<TerminalModes, uint> terminalModes, int bufferSize)
		{
			this.EnsureSessionIsOpen();
			return new Shell(base.Session, input, output, extendedOutput, terminalName, columns, rows, width, height, terminalModes, bufferSize);
		}

		/// <summary>
		/// Creates the shell.
		/// </summary>
		/// <param name="input">The input.</param>
		/// <param name="output">The output.</param>
		/// <param name="extendedOutput">The extended output.</param>
		/// <param name="terminalName">Name of the terminal.</param>
		/// <param name="columns">The columns.</param>
		/// <param name="rows">The rows.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <param name="terminalModes">The terminal mode.</param>
		/// <returns>
		/// Returns a representation of a <see cref="T:Renci.SshNet.Shell" /> object.
		/// </returns>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		// Token: 0x06000374 RID: 884 RVA: 0x0000D4CC File Offset: 0x0000B6CC
		public Shell CreateShell(Stream input, Stream output, Stream extendedOutput, string terminalName, uint columns, uint rows, uint width, uint height, IDictionary<TerminalModes, uint> terminalModes)
		{
			return this.CreateShell(input, output, extendedOutput, terminalName, columns, rows, width, height, terminalModes, 1024);
		}

		/// <summary>
		/// Creates the shell.
		/// </summary>
		/// <param name="input">The input.</param>
		/// <param name="output">The output.</param>
		/// <param name="extendedOutput">The extended output.</param>
		/// <returns>
		/// Returns a representation of a <see cref="T:Renci.SshNet.Shell" /> object.
		/// </returns>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		// Token: 0x06000375 RID: 885 RVA: 0x0000D4F4 File Offset: 0x0000B6F4
		public Shell CreateShell(Stream input, Stream output, Stream extendedOutput)
		{
			return this.CreateShell(input, output, extendedOutput, string.Empty, 0U, 0U, 0U, 0U, null, 1024);
		}

		/// <summary>
		/// Creates the shell.
		/// </summary>
		/// <param name="encoding">The encoding to use to send the input.</param>
		/// <param name="input">The input.</param>
		/// <param name="output">The output.</param>
		/// <param name="extendedOutput">The extended output.</param>
		/// <param name="terminalName">Name of the terminal.</param>
		/// <param name="columns">The columns.</param>
		/// <param name="rows">The rows.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <param name="terminalModes">The terminal mode.</param>
		/// <param name="bufferSize">Size of the internal read buffer.</param>
		/// <returns>
		/// Returns a representation of a <see cref="T:Renci.SshNet.Shell" /> object.
		/// </returns>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		// Token: 0x06000376 RID: 886 RVA: 0x0000D51C File Offset: 0x0000B71C
		public Shell CreateShell(Encoding encoding, string input, Stream output, Stream extendedOutput, string terminalName, uint columns, uint rows, uint width, uint height, IDictionary<TerminalModes, uint> terminalModes, int bufferSize)
		{
			this._inputStream = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(this._inputStream, encoding);
			streamWriter.Write(input);
			streamWriter.Flush();
			this._inputStream.Seek(0L, SeekOrigin.Begin);
			return this.CreateShell(this._inputStream, output, extendedOutput, terminalName, columns, rows, width, height, terminalModes, bufferSize);
		}

		/// <summary>
		/// Creates the shell.
		/// </summary>
		/// <param name="encoding">The encoding.</param>
		/// <param name="input">The input.</param>
		/// <param name="output">The output.</param>
		/// <param name="extendedOutput">The extended output.</param>
		/// <param name="terminalName">Name of the terminal.</param>
		/// <param name="columns">The columns.</param>
		/// <param name="rows">The rows.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <param name="terminalModes">The terminal modes.</param>
		/// <returns>
		/// Returns a representation of a <see cref="T:Renci.SshNet.Shell" /> object.
		/// </returns>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		// Token: 0x06000377 RID: 887 RVA: 0x0000D578 File Offset: 0x0000B778
		public Shell CreateShell(Encoding encoding, string input, Stream output, Stream extendedOutput, string terminalName, uint columns, uint rows, uint width, uint height, IDictionary<TerminalModes, uint> terminalModes)
		{
			return this.CreateShell(encoding, input, output, extendedOutput, terminalName, columns, rows, width, height, terminalModes, 1024);
		}

		/// <summary>
		/// Creates the shell.
		/// </summary>
		/// <param name="encoding">The encoding.</param>
		/// <param name="input">The input.</param>
		/// <param name="output">The output.</param>
		/// <param name="extendedOutput">The extended output.</param>
		/// <returns>
		/// Returns a representation of a <see cref="T:Renci.SshNet.Shell" /> object.
		/// </returns>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		// Token: 0x06000378 RID: 888 RVA: 0x0000D5A4 File Offset: 0x0000B7A4
		public Shell CreateShell(Encoding encoding, string input, Stream output, Stream extendedOutput)
		{
			return this.CreateShell(encoding, input, output, extendedOutput, string.Empty, 0U, 0U, 0U, 0U, null, 1024);
		}

		/// <summary>
		/// Creates the shell stream.
		/// </summary>
		/// <param name="terminalName">The <c>TERM</c> environment variable.</param>
		/// <param name="columns">The terminal width in columns.</param>
		/// <param name="rows">The terminal width in rows.</param>
		/// <param name="width">The terminal height in pixels.</param>
		/// <param name="height">The terminal height in pixels.</param>
		/// <param name="bufferSize">Size of the buffer.</param>
		/// <returns>
		/// The created <see cref="T:Renci.SshNet.ShellStream" /> instance.
		/// </returns>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <remarks>
		/// <para>
		/// The <c>TERM</c> environment variable contains an identifier for the text window's capabilities.
		/// You can get a detailed list of these cababilities by using the ‘infocmp’ command.
		/// </para>
		/// <para>
		/// The column/row dimensions override the pixel dimensions(when nonzero). Pixel dimensions refer
		/// to the drawable area of the window.
		/// </para>
		/// </remarks>
		// Token: 0x06000379 RID: 889 RVA: 0x0000D5CB File Offset: 0x0000B7CB
		public ShellStream CreateShellStream(string terminalName, uint columns, uint rows, uint width, uint height, int bufferSize)
		{
			return this.CreateShellStream(terminalName, columns, rows, width, height, bufferSize, null);
		}

		/// <summary>
		/// Creates the shell stream.
		/// </summary>
		/// <param name="terminalName">The <c>TERM</c> environment variable.</param>
		/// <param name="columns">The terminal width in columns.</param>
		/// <param name="rows">The terminal width in rows.</param>
		/// <param name="width">The terminal height in pixels.</param>
		/// <param name="height">The terminal height in pixels.</param>
		/// <param name="bufferSize">Size of the buffer.</param>
		/// <param name="terminalModeValues">The terminal mode values.</param>
		/// <returns>
		/// The created <see cref="T:Renci.SshNet.ShellStream" /> instance.
		/// </returns>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <remarks>
		/// <para>
		/// The <c>TERM</c> environment variable contains an identifier for the text window's capabilities.
		/// You can get a detailed list of these cababilities by using the ‘infocmp’ command.
		/// </para>
		/// <para>
		/// The column/row dimensions override the pixel dimensions(when nonzero). Pixel dimensions refer
		/// to the drawable area of the window.
		/// </para>
		/// </remarks>
		// Token: 0x0600037A RID: 890 RVA: 0x0000D5DD File Offset: 0x0000B7DD
		public ShellStream CreateShellStream(string terminalName, uint columns, uint rows, uint width, uint height, int bufferSize, IDictionary<TerminalModes, uint> terminalModeValues)
		{
			this.EnsureSessionIsOpen();
			return new ShellStream(base.Session, terminalName, columns, rows, width, height, terminalModeValues);
		}

		/// <summary>
		/// Stops forwarded ports.
		/// </summary>
		// Token: 0x0600037B RID: 891 RVA: 0x0000D5FC File Offset: 0x0000B7FC
		protected override void OnDisconnected()
		{
			base.OnDisconnected();
			for (int i = this._forwardedPorts.Count - 1; i >= 0; i--)
			{
				SshClient.DetachForwardedPort(this._forwardedPorts[i]);
				this._forwardedPorts.RemoveAt(i);
			}
		}

		/// <summary>
		/// Releases unmanaged and - optionally - managed resources
		/// </summary>
		/// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
		// Token: 0x0600037C RID: 892 RVA: 0x0000D644 File Offset: 0x0000B844
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (this._isDisposed)
			{
				return;
			}
			if (disposing)
			{
				if (this._inputStream != null)
				{
					this._inputStream.Dispose();
					this._inputStream = null;
				}
				this._isDisposed = true;
			}
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0000D67A File Offset: 0x0000B87A
		private void EnsureSessionIsOpen()
		{
			if (base.Session == null)
			{
				throw new SshConnectionException("Client not connected.");
			}
		}

		/// <summary>
		/// Holds the list of forwarded ports
		/// </summary>
		// Token: 0x04000100 RID: 256
		private readonly List<ForwardedPort> _forwardedPorts;

		/// <summary>
		/// Holds a value indicating whether the current instance is disposed.
		/// </summary>
		/// <value>
		/// <c>true</c> if the current instance is disposed; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x04000101 RID: 257
		private bool _isDisposed;

		// Token: 0x04000102 RID: 258
		private Stream _inputStream;
	}
}
