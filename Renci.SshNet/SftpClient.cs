using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Renci.SshNet.Abstractions;
using Renci.SshNet.Common;
using Renci.SshNet.Sftp;
using Renci.SshNet.Sftp.Responses;

namespace Renci.SshNet
{
	/// <summary>
	/// Implementation of the SSH File Transfer Protocol (SFTP) over SSH.
	/// </summary>
	// Token: 0x0200002A RID: 42
	public class SftpClient : BaseClient
	{
		/// <summary>
		/// Gets or sets the operation timeout.
		/// </summary>
		/// <value>
		/// The timeout to wait until an operation completes. The default value is negative
		/// one (-1) milliseconds, which indicates an infinite timeout period.
		/// </value>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x0000AD9F File Offset: 0x00008F9F
		// (set) Token: 0x060002C6 RID: 710 RVA: 0x0000ADAD File Offset: 0x00008FAD
		public TimeSpan OperationTimeout
		{
			get
			{
				base.CheckDisposed();
				return this._operationTimeout;
			}
			set
			{
				base.CheckDisposed();
				this._operationTimeout = value;
			}
		}

		/// <summary>
		/// Gets or sets the maximum size of the buffer in bytes.
		/// </summary>
		/// <value>
		/// The size of the buffer. The default buffer size is 32768 bytes (32 KB).
		/// </value>
		/// <remarks>
		/// <para>
		/// For write operations, this limits the size of the payload for
		/// individual SSH_FXP_WRITE messages. The actual size is always
		/// capped at the maximum packet size supported by the peer
		/// (minus the size of protocol fields).
		/// </para>
		/// <para>
		/// For read operations, this controls the size of the payload which
		/// is requested from the peer in each SSH_FXP_READ message. The peer
		/// will send the requested number of bytes in one or more SSH_FXP_DATA
		/// messages. To optimize the size of the SSH packets sent by the peer,
		/// the actual requested size will take into account the size of the
		/// SSH_FXP_DATA protocol fields.
		/// </para>
		/// <para>
		/// The size of the each indivual SSH_FXP_DATA message is limited to the
		/// local maximum packet size of the channel, which is set to <c>64 KB</c>
		/// for SSH.NET. However, the peer can limit this even further.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x0000ADBC File Offset: 0x00008FBC
		// (set) Token: 0x060002C8 RID: 712 RVA: 0x0000ADCA File Offset: 0x00008FCA
		public uint BufferSize
		{
			get
			{
				base.CheckDisposed();
				return this._bufferSize;
			}
			set
			{
				base.CheckDisposed();
				this._bufferSize = value;
			}
		}

		/// <summary>
		/// Gets remote working directory.
		/// </summary>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x0000ADD9 File Offset: 0x00008FD9
		public string WorkingDirectory
		{
			get
			{
				base.CheckDisposed();
				if (this._sftpSession == null)
				{
					throw new SshConnectionException("Client not connected.");
				}
				return this._sftpSession.WorkingDirectory;
			}
		}

		/// <summary>
		/// Gets sftp protocol version.
		/// </summary>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060002CA RID: 714 RVA: 0x0000ADFF File Offset: 0x00008FFF
		public int ProtocolVersion
		{
			get
			{
				base.CheckDisposed();
				if (this._sftpSession == null)
				{
					throw new SshConnectionException("Client not connected.");
				}
				return (int)this._sftpSession.ProtocolVersion;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.SftpClient" /> class.
		/// </summary>
		/// <param name="connectionInfo">The connection info.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="connectionInfo" /> is <b>null</b>.</exception>
		// Token: 0x060002CB RID: 715 RVA: 0x0000AE25 File Offset: 0x00009025
		public SftpClient(ConnectionInfo connectionInfo)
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
		/// <exception cref="T:System.ArgumentNullException"><paramref name="password" /> is <b>null</b>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="host" /> is invalid. <para>-or-</para> <paramref name="username" /> is <b>null</b> or contains only whitespace characters.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="port" /> is not within <see cref="F:System.Net.IPEndPoint.MinPort" /> and <see cref="F:System.Net.IPEndPoint.MaxPort" />.</exception>
		// Token: 0x060002CC RID: 716 RVA: 0x0000AE2F File Offset: 0x0000902F
		public SftpClient(string host, int port, string username, string password)
			: this(new PasswordConnectionInfo(host, port, username, password), true)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.SftpClient" /> class.
		/// </summary>
		/// <param name="host">Connection host.</param>
		/// <param name="username">Authentication username.</param>
		/// <param name="password">Authentication password.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="password" /> is <b>null</b>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="host" /> is invalid. <para>-or-</para> <paramref name="username" /> is <b>null</b> contains only whitespace characters.</exception>
		// Token: 0x060002CD RID: 717 RVA: 0x0000AE42 File Offset: 0x00009042
		public SftpClient(string host, string username, string password)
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
		/// <exception cref="T:System.ArgumentNullException"><paramref name="keyFiles" /> is <b>null</b>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="host" /> is invalid. <para>-or-</para> <paramref name="username" /> is nu<b>null</b>ll or contains only whitespace characters.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="port" /> is not within <see cref="F:System.Net.IPEndPoint.MinPort" /> and <see cref="F:System.Net.IPEndPoint.MaxPort" />.</exception>
		// Token: 0x060002CE RID: 718 RVA: 0x0000AE52 File Offset: 0x00009052
		public SftpClient(string host, int port, string username, params PrivateKeyFile[] keyFiles)
			: this(new PrivateKeyConnectionInfo(host, port, username, keyFiles), true)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.SftpClient" /> class.
		/// </summary>
		/// <param name="host">Connection host.</param>
		/// <param name="username">Authentication username.</param>
		/// <param name="keyFiles">Authentication private key file(s) .</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="keyFiles" /> is <b>null</b>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="host" /> is invalid. <para>-or-</para> <paramref name="username" /> is <b>null</b> or contains only whitespace characters.</exception>
		// Token: 0x060002CF RID: 719 RVA: 0x0000AE65 File Offset: 0x00009065
		public SftpClient(string host, string username, params PrivateKeyFile[] keyFiles)
			: this(host, ConnectionInfo.DefaultPort, username, keyFiles)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.SftpClient" /> class.
		/// </summary>
		/// <param name="connectionInfo">The connection info.</param>
		/// <param name="ownsConnectionInfo">Specified whether this instance owns the connection info.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="connectionInfo" /> is <c>null</c>.</exception>
		/// <remarks>
		/// If <paramref name="ownsConnectionInfo" /> is <c>true</c>, the connection info will be disposed when this
		/// instance is disposed.
		/// </remarks>
		// Token: 0x060002D0 RID: 720 RVA: 0x0000AE75 File Offset: 0x00009075
		private SftpClient(ConnectionInfo connectionInfo, bool ownsConnectionInfo)
			: this(connectionInfo, ownsConnectionInfo, new ServiceFactory())
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.SftpClient" /> class.
		/// </summary>
		/// <param name="connectionInfo">The connection info.</param>
		/// <param name="ownsConnectionInfo">Specified whether this instance owns the connection info.</param>
		/// <param name="serviceFactory">The factory to use for creating new services.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="connectionInfo" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="serviceFactory" /> is <c>null</c>.</exception>
		/// <remarks>
		/// If <paramref name="ownsConnectionInfo" /> is <c>true</c>, the connection info will be disposed when this
		/// instance is disposed.
		/// </remarks>
		// Token: 0x060002D1 RID: 721 RVA: 0x0000AE84 File Offset: 0x00009084
		internal SftpClient(ConnectionInfo connectionInfo, bool ownsConnectionInfo, IServiceFactory serviceFactory)
			: base(connectionInfo, ownsConnectionInfo, serviceFactory)
		{
			this.OperationTimeout = Renci.SshNet.Session.InfiniteTimeSpan;
			this.BufferSize = 32768U;
		}

		/// <summary>
		/// Changes remote directory to path.
		/// </summary>
		/// <param name="path">New directory path.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to change directory denied by remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPathNotFoundException"><paramref name="path" /> was not found on the remote host.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002D2 RID: 722 RVA: 0x0000AEA5 File Offset: 0x000090A5
		public void ChangeDirectory(string path)
		{
			base.CheckDisposed();
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (this._sftpSession == null)
			{
				throw new SshConnectionException("Client not connected.");
			}
			this._sftpSession.ChangeDirectory(path);
		}

		/// <summary>
		/// Changes permissions of file(s) to specified mode.
		/// </summary>
		/// <param name="path">File(s) path, may match multiple files.</param>
		/// <param name="mode">The mode.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to change permission on the path(s) was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPathNotFoundException"><paramref name="path" /> was not found on the remote host.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002D3 RID: 723 RVA: 0x0000AEDA File Offset: 0x000090DA
		public void ChangePermissions(string path, short mode)
		{
			this.Get(path).SetPermissions(mode);
		}

		/// <summary>
		/// Creates remote directory specified by path.
		/// </summary>
		/// <param name="path">Directory path to create.</param>
		/// <exception cref="T:System.ArgumentException"><paramref name="path" /> is <b>null</b> or contains only whitespace characters.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to create the directory was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002D4 RID: 724 RVA: 0x0000AEEC File Offset: 0x000090EC
		public void CreateDirectory(string path)
		{
			base.CheckDisposed();
			if (path.IsNullOrWhiteSpace())
			{
				throw new ArgumentException(path);
			}
			if (this._sftpSession == null)
			{
				throw new SshConnectionException("Client not connected.");
			}
			string canonicalPath = this._sftpSession.GetCanonicalPath(path);
			this._sftpSession.RequestMkDir(canonicalPath);
		}

		/// <summary>
		/// Deletes remote directory specified by path.
		/// </summary>
		/// <param name="path">Directory to be deleted path.</param>
		/// <exception cref="T:System.ArgumentException"><paramref name="path" /> is <b>null</b> or contains only whitespace characters.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPathNotFoundException"><paramref name="path" /> was not found on the remote host.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to delete the directory was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002D5 RID: 725 RVA: 0x0000AF3C File Offset: 0x0000913C
		public void DeleteDirectory(string path)
		{
			base.CheckDisposed();
			if (path.IsNullOrWhiteSpace())
			{
				throw new ArgumentException("path");
			}
			if (this._sftpSession == null)
			{
				throw new SshConnectionException("Client not connected.");
			}
			string canonicalPath = this._sftpSession.GetCanonicalPath(path);
			this._sftpSession.RequestRmDir(canonicalPath);
		}

		/// <summary>
		/// Deletes remote file specified by path.
		/// </summary>
		/// <param name="path">File to be deleted path.</param>
		/// <exception cref="T:System.ArgumentException"><paramref name="path" /> is <b>null</b> or contains only whitespace characters.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPathNotFoundException"><paramref name="path" /> was not found on the remote host.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to delete the file was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002D6 RID: 726 RVA: 0x0000AF90 File Offset: 0x00009190
		public void DeleteFile(string path)
		{
			base.CheckDisposed();
			if (path.IsNullOrWhiteSpace())
			{
				throw new ArgumentException("path");
			}
			if (this._sftpSession == null)
			{
				throw new SshConnectionException("Client not connected.");
			}
			string canonicalPath = this._sftpSession.GetCanonicalPath(path);
			this._sftpSession.RequestRemove(canonicalPath);
		}

		/// <summary>
		/// Renames remote file from old path to new path.
		/// </summary>
		/// <param name="oldPath">Path to the old file location.</param>
		/// <param name="newPath">Path to the new file location.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="oldPath" /> is <b>null</b>. <para>-or-</para> or <paramref name="newPath" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to rename the file was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002D7 RID: 727 RVA: 0x0000AFE2 File Offset: 0x000091E2
		public void RenameFile(string oldPath, string newPath)
		{
			this.RenameFile(oldPath, newPath, false);
		}

		/// <summary>
		/// Renames remote file from old path to new path.
		/// </summary>
		/// <param name="oldPath">Path to the old file location.</param>
		/// <param name="newPath">Path to the new file location.</param>
		/// <param name="isPosix">if set to <c>true</c> then perform a posix rename.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="oldPath" /> is <b>null</b>. <para>-or-</para> or <paramref name="newPath" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to rename the file was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002D8 RID: 728 RVA: 0x0000AFF0 File Offset: 0x000091F0
		public void RenameFile(string oldPath, string newPath, bool isPosix)
		{
			base.CheckDisposed();
			if (oldPath == null)
			{
				throw new ArgumentNullException("oldPath");
			}
			if (newPath == null)
			{
				throw new ArgumentNullException("newPath");
			}
			if (this._sftpSession == null)
			{
				throw new SshConnectionException("Client not connected.");
			}
			string canonicalPath = this._sftpSession.GetCanonicalPath(oldPath);
			string canonicalPath2 = this._sftpSession.GetCanonicalPath(newPath);
			if (isPosix)
			{
				this._sftpSession.RequestPosixRename(canonicalPath, canonicalPath2);
				return;
			}
			this._sftpSession.RequestRename(canonicalPath, canonicalPath2);
		}

		/// <summary>
		/// Creates a symbolic link from old path to new path.
		/// </summary>
		/// <param name="path">The old path.</param>
		/// <param name="linkPath">The new path.</param>
		/// <exception cref="T:System.ArgumentException"><paramref name="path" /> is <b>null</b>. <para>-or-</para> <paramref name="linkPath" /> is <b>null</b> or contains only whitespace characters.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to create the symbolic link was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002D9 RID: 729 RVA: 0x0000B06C File Offset: 0x0000926C
		public void SymbolicLink(string path, string linkPath)
		{
			base.CheckDisposed();
			if (path.IsNullOrWhiteSpace())
			{
				throw new ArgumentException("path");
			}
			if (linkPath.IsNullOrWhiteSpace())
			{
				throw new ArgumentException("linkPath");
			}
			if (this._sftpSession == null)
			{
				throw new SshConnectionException("Client not connected.");
			}
			string canonicalPath = this._sftpSession.GetCanonicalPath(path);
			string canonicalPath2 = this._sftpSession.GetCanonicalPath(linkPath);
			this._sftpSession.RequestSymLink(canonicalPath, canonicalPath2);
		}

		/// <summary>
		/// Retrieves list of files in remote directory.
		/// </summary>
		/// <param name="path">The path.</param>
		/// <param name="listCallback">The list callback.</param>
		/// <returns>
		/// A list of files.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to list the contents of the directory was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002DA RID: 730 RVA: 0x0000B0DF File Offset: 0x000092DF
		public IEnumerable<SftpFile> ListDirectory(string path, Action<int> listCallback = null)
		{
			base.CheckDisposed();
			return this.InternalListDirectory(path, listCallback);
		}

		/// <summary>
		/// Begins an asynchronous operation of retrieving list of files in remote directory.
		/// </summary>
		/// <param name="path">The path.</param>
		/// <param name="asyncCallback">The method to be called when the asynchronous write operation is completed.</param>
		/// <param name="state">A user-provided object that distinguishes this particular asynchronous write request from other requests.</param>
		/// <param name="listCallback">The list callback.</param>
		/// <returns>
		/// An <see cref="T:System.IAsyncResult" /> that references the asynchronous operation.
		/// </returns>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002DB RID: 731 RVA: 0x0000B0F0 File Offset: 0x000092F0
		public IAsyncResult BeginListDirectory(string path, AsyncCallback asyncCallback, object state, Action<int> listCallback = null)
		{
			base.CheckDisposed();
			SftpListDirectoryAsyncResult asyncResult = new SftpListDirectoryAsyncResult(asyncCallback, state);
			Action<int> <>9__1;
			ThreadAbstraction.ExecuteThread(delegate
			{
				try
				{
					SftpClient <>4__this = this;
					string path2 = path;
					Action<int> action;
					if ((action = <>9__1) == null)
					{
						action = (<>9__1 = delegate(int count)
						{
							asyncResult.Update(count);
							if (listCallback != null)
							{
								listCallback(count);
							}
						});
					}
					IEnumerable<SftpFile> enumerable = <>4__this.InternalListDirectory(path2, action);
					asyncResult.SetAsCompleted(enumerable, false);
				}
				catch (Exception ex)
				{
					asyncResult.SetAsCompleted(ex, false);
				}
			});
			return asyncResult;
		}

		/// <summary>
		/// Ends an asynchronous operation of retrieving list of files in remote directory.
		/// </summary>
		/// <param name="asyncResult">The pending asynchronous SFTP request.</param>
		/// <returns>
		/// A list of files.
		/// </returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.IAsyncResult" /> object did not come from the corresponding async method on this type.<para>-or-</para><see cref="M:Renci.SshNet.SftpClient.EndListDirectory(System.IAsyncResult)" /> was called multiple times with the same <see cref="T:System.IAsyncResult" />.</exception>
		// Token: 0x060002DC RID: 732 RVA: 0x0000B144 File Offset: 0x00009344
		public IEnumerable<SftpFile> EndListDirectory(IAsyncResult asyncResult)
		{
			SftpListDirectoryAsyncResult sftpListDirectoryAsyncResult = asyncResult as SftpListDirectoryAsyncResult;
			if (sftpListDirectoryAsyncResult == null || sftpListDirectoryAsyncResult.EndInvokeCalled)
			{
				throw new ArgumentException("Either the IAsyncResult object did not come from the corresponding async method on this type, or EndExecute was called multiple times with the same IAsyncResult.");
			}
			return sftpListDirectoryAsyncResult.EndInvoke();
		}

		/// <summary>
		/// Gets reference to remote file or directory.
		/// </summary>
		/// <param name="path">The path.</param>
		/// <returns>
		/// A reference to <see cref="T:Renci.SshNet.Sftp.SftpFile" /> file object.
		/// </returns>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPathNotFoundException"><paramref name="path" /> was not found on the remote host.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002DD RID: 733 RVA: 0x0000B174 File Offset: 0x00009374
		public SftpFile Get(string path)
		{
			base.CheckDisposed();
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (this._sftpSession == null)
			{
				throw new SshConnectionException("Client not connected.");
			}
			string canonicalPath = this._sftpSession.GetCanonicalPath(path);
			SftpFileAttributes sftpFileAttributes = this._sftpSession.RequestLStat(canonicalPath);
			return new SftpFile(this._sftpSession, canonicalPath, sftpFileAttributes);
		}

		/// <summary>
		/// Checks whether file or directory exists;
		/// </summary>
		/// <param name="path">The path.</param>
		/// <returns>
		/// <c>true</c> if directory or file exists; otherwise <c>false</c>.
		/// </returns>
		/// <exception cref="T:System.ArgumentException"><paramref name="path" /> is <b>null</b> or contains only whitespace characters.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to perform the operation was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002DE RID: 734 RVA: 0x0000B1D0 File Offset: 0x000093D0
		public bool Exists(string path)
		{
			base.CheckDisposed();
			if (path.IsNullOrWhiteSpace())
			{
				throw new ArgumentException("path");
			}
			if (this._sftpSession == null)
			{
				throw new SshConnectionException("Client not connected.");
			}
			string canonicalPath = this._sftpSession.GetCanonicalPath(path);
			bool flag;
			try
			{
				this._sftpSession.RequestLStat(canonicalPath);
				flag = true;
			}
			catch (SftpPathNotFoundException)
			{
				flag = false;
			}
			return flag;
		}

		/// <summary>
		/// Downloads remote file specified by the path into the stream.
		/// </summary>
		/// <param name="path">File to download.</param>
		/// <param name="output">Stream to write the file into.</param>
		/// <param name="downloadCallback">The download callback.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="output" /> is <b>null</b>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="path" /> is <b>null</b> or contains only whitespace characters.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to perform the operation was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPathNotFoundException"><paramref name="path" /> was not found on the remote host.</exception>/// 
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// Method calls made by this method to <paramref name="output" />, may under certain conditions result in exceptions thrown by the stream.
		/// </remarks>
		// Token: 0x060002DF RID: 735 RVA: 0x0000B240 File Offset: 0x00009440
		public void DownloadFile(string path, Stream output, Action<ulong> downloadCallback = null)
		{
			base.CheckDisposed();
			this.InternalDownloadFile(path, output, null, downloadCallback);
		}

		/// <summary>
		/// Begins an asynchronous file downloading into the stream.
		/// </summary>
		/// <param name="path">The path.</param>
		/// <param name="output">The output.</param>
		/// <returns>
		/// An <see cref="T:System.IAsyncResult" /> that references the asynchronous operation.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="output" /> is <b>null</b>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="path" /> is <b>null</b> or contains only whitespace characters.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to perform the operation was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// Method calls made by this method to <paramref name="output" />, may under certain conditions result in exceptions thrown by the stream.
		/// </remarks>
		// Token: 0x060002E0 RID: 736 RVA: 0x0000B252 File Offset: 0x00009452
		public IAsyncResult BeginDownloadFile(string path, Stream output)
		{
			return this.BeginDownloadFile(path, output, null, null, null);
		}

		/// <summary>
		/// Begins an asynchronous file downloading into the stream.
		/// </summary>
		/// <param name="path">The path.</param>
		/// <param name="output">The output.</param>
		/// <param name="asyncCallback">The method to be called when the asynchronous write operation is completed.</param>
		/// <returns>
		/// An <see cref="T:System.IAsyncResult" /> that references the asynchronous operation.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="output" /> is <b>null</b>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="path" /> is <b>null</b> or contains only whitespace characters.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to perform the operation was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// Method calls made by this method to <paramref name="output" />, may under certain conditions result in exceptions thrown by the stream.
		/// </remarks>
		// Token: 0x060002E1 RID: 737 RVA: 0x0000B25F File Offset: 0x0000945F
		public IAsyncResult BeginDownloadFile(string path, Stream output, AsyncCallback asyncCallback)
		{
			return this.BeginDownloadFile(path, output, asyncCallback, null, null);
		}

		/// <summary>
		/// Begins an asynchronous file downloading into the stream.
		/// </summary>
		/// <param name="path">The path.</param>
		/// <param name="output">The output.</param>
		/// <param name="asyncCallback">The method to be called when the asynchronous write operation is completed.</param>
		/// <param name="state">A user-provided object that distinguishes this particular asynchronous write request from other requests.</param>
		/// <param name="downloadCallback">The download callback.</param>
		/// <returns>
		/// An <see cref="T:System.IAsyncResult" /> that references the asynchronous operation.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="output" /> is <b>null</b>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="path" /> is <b>null</b> or contains only whitespace characters.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// Method calls made by this method to <paramref name="output" />, may under certain conditions result in exceptions thrown by the stream.
		/// </remarks>
		// Token: 0x060002E2 RID: 738 RVA: 0x0000B26C File Offset: 0x0000946C
		public IAsyncResult BeginDownloadFile(string path, Stream output, AsyncCallback asyncCallback, object state, Action<ulong> downloadCallback = null)
		{
			base.CheckDisposed();
			if (path.IsNullOrWhiteSpace())
			{
				throw new ArgumentException("path");
			}
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			SftpDownloadAsyncResult asyncResult = new SftpDownloadAsyncResult(asyncCallback, state);
			Action<ulong> <>9__1;
			ThreadAbstraction.ExecuteThread(delegate
			{
				try
				{
					SftpClient <>4__this = this;
					string path2 = path;
					Stream output2 = output;
					SftpDownloadAsyncResult asyncResult2 = asyncResult;
					Action<ulong> action;
					if ((action = <>9__1) == null)
					{
						action = (<>9__1 = delegate(ulong offset)
						{
							asyncResult.Update(offset);
							if (downloadCallback != null)
							{
								downloadCallback(offset);
							}
						});
					}
					<>4__this.InternalDownloadFile(path2, output2, asyncResult2, action);
					asyncResult.SetAsCompleted(null, false);
				}
				catch (Exception ex)
				{
					asyncResult.SetAsCompleted(ex, false);
				}
			});
			return asyncResult;
		}

		/// <summary>
		/// Ends an asynchronous file downloading into the stream.
		/// </summary>
		/// <param name="asyncResult">The pending asynchronous SFTP request.</param>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.IAsyncResult" /> object did not come from the corresponding async method on this type.<para>-or-</para><see cref="M:Renci.SshNet.SftpClient.EndDownloadFile(System.IAsyncResult)" /> was called multiple times with the same <see cref="T:System.IAsyncResult" />.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to perform the operation was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPathNotFoundException">The path was not found on the remote host.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		// Token: 0x060002E3 RID: 739 RVA: 0x0000B2F0 File Offset: 0x000094F0
		public void EndDownloadFile(IAsyncResult asyncResult)
		{
			SftpDownloadAsyncResult sftpDownloadAsyncResult = asyncResult as SftpDownloadAsyncResult;
			if (sftpDownloadAsyncResult == null || sftpDownloadAsyncResult.EndInvokeCalled)
			{
				throw new ArgumentException("Either the IAsyncResult object did not come from the corresponding async method on this type, or EndExecute was called multiple times with the same IAsyncResult.");
			}
			sftpDownloadAsyncResult.EndInvoke();
		}

		/// <summary>
		/// Uploads stream into remote file.
		/// </summary>
		/// <param name="input">Data input stream.</param>
		/// <param name="path">Remote file path.</param>
		/// <param name="uploadCallback">The upload callback.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="input" /> is <b>null</b>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="path" /> is <b>null</b> or contains only whitespace characters.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to upload the file was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// Method calls made by this method to <paramref name="input" />, may under certain conditions result in exceptions thrown by the stream.
		/// </remarks>
		// Token: 0x060002E4 RID: 740 RVA: 0x0000B320 File Offset: 0x00009520
		public void UploadFile(Stream input, string path, Action<ulong> uploadCallback = null)
		{
			this.UploadFile(input, path, true, uploadCallback);
		}

		/// <summary>
		/// Uploads stream into remote file.
		/// </summary>
		/// <param name="input">Data input stream.</param>
		/// <param name="path">Remote file path.</param>
		/// <param name="canOverride">if set to <c>true</c> then existing file will be overwritten.</param>
		/// <param name="uploadCallback">The upload callback.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="input" /> is <b>null</b>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="path" /> is <b>null</b> or contains only whitespace characters.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to upload the file was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// Method calls made by this method to <paramref name="input" />, may under certain conditions result in exceptions thrown by the stream.
		/// </remarks>
		// Token: 0x060002E5 RID: 741 RVA: 0x0000B32C File Offset: 0x0000952C
		public void UploadFile(Stream input, string path, bool canOverride, Action<ulong> uploadCallback = null)
		{
			base.CheckDisposed();
			Flags flags = Flags.Write | Flags.Truncate;
			if (canOverride)
			{
				flags |= Flags.CreateNewOrOpen;
			}
			else
			{
				flags |= Flags.CreateNew;
			}
			this.InternalUploadFile(input, path, flags, null, uploadCallback);
		}

		/// <summary>
		/// Begins an asynchronous uploading the stream into remote file.
		/// </summary>
		/// <param name="input">Data input stream.</param>
		/// <param name="path">Remote file path.</param>
		/// <returns>
		/// An <see cref="T:System.IAsyncResult" /> that references the asynchronous operation.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="input" /> is <b>null</b>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="path" /> is <b>null</b> or contains only whitespace characters.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to list the contents of the directory was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// <para>
		/// Method calls made by this method to <paramref name="input" />, may under certain conditions result in exceptions thrown by the stream.
		/// </para>
		/// <para>
		/// If the remote file already exists, it is overwritten and truncated.
		/// </para>
		/// </remarks>
		// Token: 0x060002E6 RID: 742 RVA: 0x0000B35C File Offset: 0x0000955C
		public IAsyncResult BeginUploadFile(Stream input, string path)
		{
			return this.BeginUploadFile(input, path, true, null, null, null);
		}

		/// <summary>
		/// Begins an asynchronous uploading the stream into remote file.
		/// </summary>
		/// <param name="input">Data input stream.</param>
		/// <param name="path">Remote file path.</param>
		/// <param name="asyncCallback">The method to be called when the asynchronous write operation is completed.</param>
		/// <returns>
		/// An <see cref="T:System.IAsyncResult" /> that references the asynchronous operation.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="input" /> is <b>null</b>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="path" /> is <b>null</b> or contains only whitespace characters.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to list the contents of the directory was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// <para>
		/// Method calls made by this method to <paramref name="input" />, may under certain conditions result in exceptions thrown by the stream.
		/// </para>
		/// <para>
		/// If the remote file already exists, it is overwritten and truncated.
		/// </para>
		/// </remarks>
		// Token: 0x060002E7 RID: 743 RVA: 0x0000B36A File Offset: 0x0000956A
		public IAsyncResult BeginUploadFile(Stream input, string path, AsyncCallback asyncCallback)
		{
			return this.BeginUploadFile(input, path, true, asyncCallback, null, null);
		}

		/// <summary>
		/// Begins an asynchronous uploading the stream into remote file.
		/// </summary>
		/// <param name="input">Data input stream.</param>
		/// <param name="path">Remote file path.</param>
		/// <param name="asyncCallback">The method to be called when the asynchronous write operation is completed.</param>
		/// <param name="state">A user-provided object that distinguishes this particular asynchronous write request from other requests.</param>
		/// <param name="uploadCallback">The upload callback.</param>
		/// <returns>
		/// An <see cref="T:System.IAsyncResult" /> that references the asynchronous operation.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="input" /> is <b>null</b>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="path" /> is <b>null</b> or contains only whitespace characters.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to list the contents of the directory was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// <para>
		/// Method calls made by this method to <paramref name="input" />, may under certain conditions result in exceptions thrown by the stream.
		/// </para>
		/// <para>
		/// If the remote file already exists, it is overwritten and truncated.
		/// </para>
		/// </remarks>
		// Token: 0x060002E8 RID: 744 RVA: 0x0000B378 File Offset: 0x00009578
		public IAsyncResult BeginUploadFile(Stream input, string path, AsyncCallback asyncCallback, object state, Action<ulong> uploadCallback = null)
		{
			return this.BeginUploadFile(input, path, true, asyncCallback, state, uploadCallback);
		}

		/// <summary>
		/// Begins an asynchronous uploading the stream into remote file.
		/// </summary>
		/// <param name="input">Data input stream.</param>
		/// <param name="path">Remote file path.</param>
		/// <param name="canOverride">Specified whether an existing file can be overwritten.</param>
		/// <param name="asyncCallback">The method to be called when the asynchronous write operation is completed.</param>
		/// <param name="state">A user-provided object that distinguishes this particular asynchronous write request from other requests.</param>
		/// <param name="uploadCallback">The upload callback.</param>
		/// <returns>
		/// An <see cref="T:System.IAsyncResult" /> that references the asynchronous operation.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="input" /> is <b>null</b>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="path" /> is <b>null</b> or contains only whitespace characters.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// <para>
		/// Method calls made by this method to <paramref name="input" />, may under certain conditions result in exceptions thrown by the stream.
		/// </para>
		/// <para>
		/// When <paramref name="path" /> refers to an existing file, set <paramref name="canOverride" /> to <c>true</c> to overwrite and truncate that file.
		/// If <paramref name="canOverride" /> is <c>false</c>, the upload will fail and <see cref="M:Renci.SshNet.SftpClient.EndUploadFile(System.IAsyncResult)" /> will throw an
		/// <see cref="T:Renci.SshNet.Common.SshException" />.
		/// </para>
		/// </remarks>
		// Token: 0x060002E9 RID: 745 RVA: 0x0000B388 File Offset: 0x00009588
		public IAsyncResult BeginUploadFile(Stream input, string path, bool canOverride, AsyncCallback asyncCallback, object state, Action<ulong> uploadCallback = null)
		{
			base.CheckDisposed();
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (path.IsNullOrWhiteSpace())
			{
				throw new ArgumentException("path");
			}
			Flags flags = Flags.Write | Flags.Truncate;
			if (canOverride)
			{
				flags |= Flags.CreateNewOrOpen;
			}
			else
			{
				flags |= Flags.CreateNew;
			}
			SftpUploadAsyncResult asyncResult = new SftpUploadAsyncResult(asyncCallback, state);
			Action<ulong> <>9__1;
			ThreadAbstraction.ExecuteThread(delegate
			{
				try
				{
					SftpClient <>4__this = this;
					Stream input2 = input;
					string path2 = path;
					Flags flags2 = flags;
					SftpUploadAsyncResult asyncResult2 = asyncResult;
					Action<ulong> action;
					if ((action = <>9__1) == null)
					{
						action = (<>9__1 = delegate(ulong offset)
						{
							asyncResult.Update(offset);
							if (uploadCallback != null)
							{
								uploadCallback(offset);
							}
						});
					}
					<>4__this.InternalUploadFile(input2, path2, flags2, asyncResult2, action);
					asyncResult.SetAsCompleted(null, false);
				}
				catch (Exception ex)
				{
					asyncResult.SetAsCompleted(ex, false);
				}
			});
			return asyncResult;
		}

		/// <summary>
		/// Ends an asynchronous uploading the stream into remote file.
		/// </summary>
		/// <param name="asyncResult">The pending asynchronous SFTP request.</param>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.IAsyncResult" /> object did not come from the corresponding async method on this type.<para>-or-</para><see cref="M:Renci.SshNet.SftpClient.EndUploadFile(System.IAsyncResult)" /> was called multiple times with the same <see cref="T:System.IAsyncResult" />.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPathNotFoundException">The directory of the file was not found on the remote host.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPermissionDeniedException">Permission to upload the file was denied by the remote host. <para>-or-</para> A SSH command was denied by the server.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshException">A SSH error where <see cref="P:System.Exception.Message" /> is the message from the remote host.</exception>
		// Token: 0x060002EA RID: 746 RVA: 0x0000B43C File Offset: 0x0000963C
		public void EndUploadFile(IAsyncResult asyncResult)
		{
			SftpUploadAsyncResult sftpUploadAsyncResult = asyncResult as SftpUploadAsyncResult;
			if (sftpUploadAsyncResult == null || sftpUploadAsyncResult.EndInvokeCalled)
			{
				throw new ArgumentException("Either the IAsyncResult object did not come from the corresponding async method on this type, or EndExecute was called multiple times with the same IAsyncResult.");
			}
			sftpUploadAsyncResult.EndInvoke();
		}

		/// <summary>
		/// Gets status using statvfs@openssh.com request.
		/// </summary>
		/// <param name="path">The path.</param>
		/// <returns>
		/// A <see cref="T:Renci.SshNet.Sftp.SftpFileSytemInformation" /> instance that contains file status information.
		/// </returns>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002EB RID: 747 RVA: 0x0000B46C File Offset: 0x0000966C
		public SftpFileSytemInformation GetStatus(string path)
		{
			base.CheckDisposed();
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (this._sftpSession == null)
			{
				throw new SshConnectionException("Client not connected.");
			}
			string canonicalPath = this._sftpSession.GetCanonicalPath(path);
			return this._sftpSession.RequestStatVfs(canonicalPath, false);
		}

		/// <summary>
		/// Appends lines to a file, and closes the file.
		/// </summary>
		/// <param name="path">The file to append the lines to. The file is created if it does not already exist.</param>
		/// <param name="contents">The lines to append to the file.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is<b>null</b> <para>-or-</para> <paramref name="contents" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPathNotFoundException"><paramref name="path" /> was not found on the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002EC RID: 748 RVA: 0x0000B4BC File Offset: 0x000096BC
		public void AppendAllLines(string path, IEnumerable<string> contents)
		{
			base.CheckDisposed();
			if (contents == null)
			{
				throw new ArgumentNullException("contents");
			}
			using (StreamWriter streamWriter = this.AppendText(path))
			{
				foreach (string text in contents)
				{
					streamWriter.WriteLine(text);
				}
			}
		}

		/// <summary>
		/// Appends lines to a file by using a specified encoding, and closes the file.
		/// </summary>
		/// <param name="path">The file to append the lines to. The file is created if it does not already exist.</param>
		/// <param name="contents">The lines to append to the file.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>. <para>-or-</para> <paramref name="contents" /> is <b>null</b>. <para>-or-</para> <paramref name="encoding" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPathNotFoundException"><paramref name="path" /> was not found on the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002ED RID: 749 RVA: 0x0000B538 File Offset: 0x00009738
		public void AppendAllLines(string path, IEnumerable<string> contents, Encoding encoding)
		{
			base.CheckDisposed();
			if (contents == null)
			{
				throw new ArgumentNullException("contents");
			}
			using (StreamWriter streamWriter = this.AppendText(path, encoding))
			{
				foreach (string text in contents)
				{
					streamWriter.WriteLine(text);
				}
			}
		}

		/// <summary>
		/// Appends the specified string to the file, and closes the file. 
		/// </summary>
		/// <param name="path">The file to append the specified string to.</param>
		/// <param name="contents">The string to append to the file.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>. <para>-or-</para> <paramref name="contents" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPathNotFoundException"><paramref name="path" /> was not found on the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002EE RID: 750 RVA: 0x0000B5B4 File Offset: 0x000097B4
		public void AppendAllText(string path, string contents)
		{
			using (StreamWriter streamWriter = this.AppendText(path))
			{
				streamWriter.Write(contents);
			}
		}

		/// <summary>
		/// Appends the specified string to the file, and closes the file.
		/// </summary>
		/// <param name="path">The file to append the specified string to.</param>
		/// <param name="contents">The string to append to the file.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>. <para>-or-</para> <paramref name="contents" /> is <b>null</b>. <para>-or-</para> <paramref name="encoding" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPathNotFoundException"><paramref name="path" /> was not found on the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002EF RID: 751 RVA: 0x0000B5EC File Offset: 0x000097EC
		public void AppendAllText(string path, string contents, Encoding encoding)
		{
			using (StreamWriter streamWriter = this.AppendText(path, encoding))
			{
				streamWriter.Write(contents);
			}
		}

		/// <summary>
		/// Creates a <see cref="T:System.IO.StreamWriter" /> that appends UTF-8 encoded text to an existing file.
		/// </summary>
		/// <param name="path">The path to the file to append to.</param>
		/// <returns>
		/// A <see cref="T:System.IO.StreamWriter" /> that appends UTF-8 encoded text to an existing file.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPathNotFoundException"><paramref name="path" /> was not found on the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002F0 RID: 752 RVA: 0x0000B628 File Offset: 0x00009828
		public StreamWriter AppendText(string path)
		{
			return this.AppendText(path, Encoding.UTF8);
		}

		/// <summary>
		/// Creates a <see cref="T:System.IO.StreamWriter" /> that appends text to an existing file using the specified encoding.
		/// </summary>
		/// <param name="path">The path to the file to append to.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <returns>
		/// A <see cref="T:System.IO.StreamWriter" /> that appends text to an existing file using the specified encoding.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>. <para>-or-</para> <paramref name="encoding" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPathNotFoundException"><paramref name="path" /> was not found on the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002F1 RID: 753 RVA: 0x0000B636 File Offset: 0x00009836
		public StreamWriter AppendText(string path, Encoding encoding)
		{
			base.CheckDisposed();
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			return new StreamWriter(new SftpFileStream(this._sftpSession, path, FileMode.Append, FileAccess.Write, (int)this._bufferSize), encoding);
		}

		/// <summary>
		/// Creates or overwrites a file in the specified path.
		/// </summary>
		/// <param name="path">The path and name of the file to create.</param>
		/// <returns>
		/// A <see cref="T:Renci.SshNet.Sftp.SftpFileStream" /> that provides read/write access to the file specified in path.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// If the target file already exists, it is first truncated to zero bytes.
		/// </remarks>
		// Token: 0x060002F2 RID: 754 RVA: 0x0000B666 File Offset: 0x00009866
		public SftpFileStream Create(string path)
		{
			base.CheckDisposed();
			return new SftpFileStream(this._sftpSession, path, FileMode.Create, FileAccess.ReadWrite, (int)this._bufferSize);
		}

		/// <summary>
		/// Creates or overwrites the specified file.
		/// </summary>
		/// <param name="path">The path and name of the file to create.</param>
		/// <param name="bufferSize">The number of bytes buffered for reads and writes to the file.</param>
		/// <returns>
		/// A <see cref="T:Renci.SshNet.Sftp.SftpFileStream" /> that provides read/write access to the file specified in path.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// If the target file already exists, it is first truncated to zero bytes.
		/// </remarks>
		// Token: 0x060002F3 RID: 755 RVA: 0x0000B682 File Offset: 0x00009882
		public SftpFileStream Create(string path, int bufferSize)
		{
			base.CheckDisposed();
			return new SftpFileStream(this._sftpSession, path, FileMode.Create, FileAccess.ReadWrite, bufferSize);
		}

		/// <summary>
		/// Creates or opens a file for writing UTF-8 encoded text.
		/// </summary>
		/// <param name="path">The file to be opened for writing.</param>
		/// <returns>
		/// A <see cref="T:System.IO.StreamWriter" /> that writes to the specified file using UTF-8 encoding.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// <para>
		/// If the target file already exists, it is overwritten. It is not first truncated to zero bytes.
		/// </para>
		/// <para>
		/// If the target file does not exist, it is created.
		/// </para>
		/// </remarks>
		// Token: 0x060002F4 RID: 756 RVA: 0x0000B699 File Offset: 0x00009899
		public StreamWriter CreateText(string path)
		{
			return this.CreateText(path, Encoding.UTF8);
		}

		/// <summary>
		/// Creates or opens a file for writing text using the specified encoding.
		/// </summary>
		/// <param name="path">The file to be opened for writing.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <returns>
		/// A <see cref="T:System.IO.StreamWriter" /> that writes to the specified file using the specified encoding.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// <para>
		/// If the target file already exists, it is overwritten. It is not first truncated to zero bytes.
		/// </para>
		/// <para>
		/// If the target file does not exist, it is created.
		/// </para>
		/// </remarks>
		// Token: 0x060002F5 RID: 757 RVA: 0x0000B6A7 File Offset: 0x000098A7
		public StreamWriter CreateText(string path, Encoding encoding)
		{
			base.CheckDisposed();
			return new StreamWriter(this.OpenWrite(path), encoding);
		}

		/// <summary>
		/// Deletes the specified file or directory.
		/// </summary>
		/// <param name="path">The name of the file or directory to be deleted. Wildcard characters are not supported.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPathNotFoundException"><paramref name="path" /> was not found on the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002F6 RID: 758 RVA: 0x0000B6BC File Offset: 0x000098BC
		public void Delete(string path)
		{
			this.Get(path).Delete();
		}

		/// <summary>
		/// Returns the date and time the specified file or directory was last accessed.
		/// </summary>
		/// <param name="path">The file or directory for which to obtain access date and time information.</param>
		/// <returns>
		/// A <see cref="T:System.DateTime" /> structure set to the date and time that the specified file or directory was last accessed.
		/// This value is expressed in local time.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002F7 RID: 759 RVA: 0x0000B6CA File Offset: 0x000098CA
		public DateTime GetLastAccessTime(string path)
		{
			return this.Get(path).LastAccessTime;
		}

		/// <summary>
		/// Returns the date and time, in coordinated universal time (UTC), that the specified file or directory was last accessed.
		/// </summary>
		/// <param name="path">The file or directory for which to obtain access date and time information.</param>
		/// <returns>
		/// A <see cref="T:System.DateTime" /> structure set to the date and time that the specified file or directory was last accessed.
		/// This value is expressed in UTC time.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002F8 RID: 760 RVA: 0x0000B6D8 File Offset: 0x000098D8
		public DateTime GetLastAccessTimeUtc(string path)
		{
			return this.GetLastAccessTime(path).ToUniversalTime();
		}

		/// <summary>
		/// Returns the date and time the specified file or directory was last written to.
		/// </summary>
		/// <param name="path">The file or directory for which to obtain write date and time information.</param>
		/// <returns>
		/// A <see cref="T:System.DateTime" /> structure set to the date and time that the specified file or directory was last written to.
		/// This value is expressed in local time.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002F9 RID: 761 RVA: 0x0000B6F4 File Offset: 0x000098F4
		public DateTime GetLastWriteTime(string path)
		{
			return this.Get(path).LastWriteTime;
		}

		/// <summary>
		/// Returns the date and time, in coordinated universal time (UTC), that the specified file or directory was last written to.
		/// </summary>
		/// <param name="path">The file or directory for which to obtain write date and time information.</param>
		/// <returns>
		/// A <see cref="T:System.DateTime" /> structure set to the date and time that the specified file or directory was last written to.
		/// This value is expressed in UTC time.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002FA RID: 762 RVA: 0x0000B704 File Offset: 0x00009904
		public DateTime GetLastWriteTimeUtc(string path)
		{
			return this.GetLastWriteTime(path).ToUniversalTime();
		}

		/// <summary>
		/// Opens a <see cref="T:Renci.SshNet.Sftp.SftpFileStream" /> on the specified path with read/write access.
		/// </summary>
		/// <param name="path">The file to open.</param>
		/// <param name="mode">A <see cref="T:System.IO.FileMode" /> value that specifies whether a file is created if one does not exist, and determines whether the contents of existing files are retained or overwritten.</param>
		/// <returns>
		/// An unshared <see cref="T:Renci.SshNet.Sftp.SftpFileStream" /> that provides access to the specified file, with the specified mode and read/write access.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002FB RID: 763 RVA: 0x0000B720 File Offset: 0x00009920
		public SftpFileStream Open(string path, FileMode mode)
		{
			return this.Open(path, mode, FileAccess.ReadWrite);
		}

		/// <summary>
		/// Opens a <see cref="T:Renci.SshNet.Sftp.SftpFileStream" /> on the specified path, with the specified mode and access.
		/// </summary>
		/// <param name="path">The file to open.</param>
		/// <param name="mode">A <see cref="T:System.IO.FileMode" /> value that specifies whether a file is created if one does not exist, and determines whether the contents of existing files are retained or overwritten.</param>
		/// <param name="access">A <see cref="T:System.IO.FileAccess" /> value that specifies the operations that can be performed on the file.</param>
		/// <returns>
		/// An unshared <see cref="T:Renci.SshNet.Sftp.SftpFileStream" /> that provides access to the specified file, with the specified mode and access.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002FC RID: 764 RVA: 0x0000B72B File Offset: 0x0000992B
		public SftpFileStream Open(string path, FileMode mode, FileAccess access)
		{
			base.CheckDisposed();
			return new SftpFileStream(this._sftpSession, path, mode, access, (int)this._bufferSize);
		}

		/// <summary>
		/// Opens an existing file for reading.
		/// </summary>
		/// <param name="path">The file to be opened for reading.</param>
		/// <returns>
		/// A read-only <see cref="T:Renci.SshNet.Sftp.SftpFileStream" /> on the specified path.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002FD RID: 765 RVA: 0x0000B747 File Offset: 0x00009947
		public SftpFileStream OpenRead(string path)
		{
			return this.Open(path, FileMode.Open, FileAccess.Read);
		}

		/// <summary>
		/// Opens an existing UTF-8 encoded text file for reading.
		/// </summary>
		/// <param name="path">The file to be opened for reading.</param>
		/// <returns>
		/// A <see cref="T:System.IO.StreamReader" /> on the specified path.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x060002FE RID: 766 RVA: 0x0000B752 File Offset: 0x00009952
		public StreamReader OpenText(string path)
		{
			return new StreamReader(this.OpenRead(path), Encoding.UTF8);
		}

		/// <summary>
		/// Opens a file for writing.
		/// </summary>
		/// <param name="path">The file to be opened for writing.</param>
		/// <returns>
		/// An unshared <see cref="T:Renci.SshNet.Sftp.SftpFileStream" /> object on the specified path with <see cref="F:System.IO.FileAccess.Write" /> access.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// If the file does not exist, it is created.
		/// </remarks>
		// Token: 0x060002FF RID: 767 RVA: 0x0000B765 File Offset: 0x00009965
		public SftpFileStream OpenWrite(string path)
		{
			base.CheckDisposed();
			return new SftpFileStream(this._sftpSession, path, FileMode.OpenOrCreate, FileAccess.Write, (int)this._bufferSize);
		}

		/// <summary>
		/// Opens a binary file, reads the contents of the file into a byte array, and closes the file.
		/// </summary>
		/// <param name="path">The file to open for reading.</param>
		/// <returns>
		/// A byte array containing the contents of the file.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x06000300 RID: 768 RVA: 0x0000B784 File Offset: 0x00009984
		public byte[] ReadAllBytes(string path)
		{
			byte[] array2;
			using (SftpFileStream sftpFileStream = this.OpenRead(path))
			{
				byte[] array = new byte[sftpFileStream.Length];
				sftpFileStream.Read(array, 0, array.Length);
				array2 = array;
			}
			return array2;
		}

		/// <summary>
		/// Opens a text file, reads all lines of the file using UTF-8 encoding, and closes the file.
		/// </summary>
		/// <param name="path">The file to open for reading.</param>
		/// <returns>
		/// A string array containing all lines of the file.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x06000301 RID: 769 RVA: 0x0000B7D4 File Offset: 0x000099D4
		public string[] ReadAllLines(string path)
		{
			return this.ReadAllLines(path, Encoding.UTF8);
		}

		/// <summary>
		/// Opens a file, reads all lines of the file with the specified encoding, and closes the file.
		/// </summary>
		/// <param name="path">The file to open for reading.</param>
		/// <param name="encoding">The encoding applied to the contents of the file.</param>
		/// <returns>
		/// A string array containing all lines of the file.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x06000302 RID: 770 RVA: 0x0000B7E4 File Offset: 0x000099E4
		public string[] ReadAllLines(string path, Encoding encoding)
		{
			List<string> list = new List<string>();
			using (StreamReader streamReader = new StreamReader(this.OpenRead(path), encoding))
			{
				while (!streamReader.EndOfStream)
				{
					list.Add(streamReader.ReadLine());
				}
			}
			return list.ToArray();
		}

		/// <summary>
		/// Opens a text file, reads all lines of the file with the UTF-8 encoding, and closes the file.
		/// </summary>
		/// <param name="path">The file to open for reading.</param>
		/// <returns>
		/// A string containing all lines of the file.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x06000303 RID: 771 RVA: 0x0000B840 File Offset: 0x00009A40
		public string ReadAllText(string path)
		{
			return this.ReadAllText(path, Encoding.UTF8);
		}

		/// <summary>
		/// Opens a file, reads all lines of the file with the specified encoding, and closes the file.
		/// </summary>
		/// <param name="path">The file to open for reading.</param>
		/// <param name="encoding">The encoding applied to the contents of the file.</param>
		/// <returns>
		/// A string containing all lines of the file.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x06000304 RID: 772 RVA: 0x0000B850 File Offset: 0x00009A50
		public string ReadAllText(string path, Encoding encoding)
		{
			string text;
			using (StreamReader streamReader = new StreamReader(this.OpenRead(path), encoding))
			{
				text = streamReader.ReadToEnd();
			}
			return text;
		}

		/// <summary>
		/// Reads the lines of a file with the UTF-8 encoding.
		/// </summary>
		/// <param name="path">The file to read.</param>
		/// <returns>
		/// The lines of the file.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x06000305 RID: 773 RVA: 0x0000B890 File Offset: 0x00009A90
		public IEnumerable<string> ReadLines(string path)
		{
			return this.ReadAllLines(path);
		}

		/// <summary>
		/// Read the lines of a file that has a specified encoding.
		/// </summary>
		/// <param name="path">The file to read.</param>
		/// <param name="encoding">The encoding that is applied to the contents of the file.</param>
		/// <returns>
		/// The lines of the file.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x06000306 RID: 774 RVA: 0x0000B899 File Offset: 0x00009A99
		public IEnumerable<string> ReadLines(string path, Encoding encoding)
		{
			return this.ReadAllLines(path, encoding);
		}

		/// <summary>
		/// Sets the date and time the specified file was last accessed.
		/// </summary>
		/// <param name="path">The file for which to set the access date and time information.</param>
		/// <param name="lastAccessTime">A <see cref="T:System.DateTime" /> containing the value to set for the last access date and time of path. This value is expressed in local time.</param>
		// Token: 0x06000307 RID: 775 RVA: 0x0000B8A3 File Offset: 0x00009AA3
		[Obsolete("Note: This method currently throws NotImplementedException because it has not yet been implemented.")]
		public void SetLastAccessTime(string path, DateTime lastAccessTime)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Sets the date and time, in coordinated universal time (UTC), that the specified file was last accessed.
		/// </summary>
		/// <param name="path">The file for which to set the access date and time information.</param>
		/// <param name="lastAccessTimeUtc">A <see cref="T:System.DateTime" /> containing the value to set for the last access date and time of path. This value is expressed in UTC time.</param>
		// Token: 0x06000308 RID: 776 RVA: 0x0000B8A3 File Offset: 0x00009AA3
		[Obsolete("Note: This method currently throws NotImplementedException because it has not yet been implemented.")]
		public void SetLastAccessTimeUtc(string path, DateTime lastAccessTimeUtc)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Sets the date and time that the specified file was last written to.
		/// </summary>
		/// <param name="path">The file for which to set the date and time information.</param>
		/// <param name="lastWriteTime">A System.DateTime containing the value to set for the last write date and time of path. This value is expressed in local time.</param>
		// Token: 0x06000309 RID: 777 RVA: 0x0000B8A3 File Offset: 0x00009AA3
		[Obsolete("Note: This method currently throws NotImplementedException because it has not yet been implemented.")]
		public void SetLastWriteTime(string path, DateTime lastWriteTime)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Sets the date and time, in coordinated universal time (UTC), that the specified file was last written to.
		/// </summary>
		/// <param name="path">The file for which to set the date and time information.</param>
		/// <param name="lastWriteTimeUtc">A System.DateTime containing the value to set for the last write date and time of path. This value is expressed in UTC time.</param>
		// Token: 0x0600030A RID: 778 RVA: 0x0000B8A3 File Offset: 0x00009AA3
		[Obsolete("Note: This method currently throws NotImplementedException because it has not yet been implemented.")]
		public void SetLastWriteTimeUtc(string path, DateTime lastWriteTimeUtc)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Writes the specified byte array to the specified file, and closes the file.
		/// </summary>
		/// <param name="path">The file to write to.</param>
		/// <param name="bytes">The bytes to write to the file.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// <para>
		/// If the target file already exists, it is overwritten. It is not first truncated to zero bytes.
		/// </para>
		/// <para>
		/// If the target file does not exist, it is created.
		/// </para>
		/// </remarks>
		// Token: 0x0600030B RID: 779 RVA: 0x0000B8AC File Offset: 0x00009AAC
		public void WriteAllBytes(string path, byte[] bytes)
		{
			using (SftpFileStream sftpFileStream = this.OpenWrite(path))
			{
				sftpFileStream.Write(bytes, 0, bytes.Length);
			}
		}

		/// <summary>
		/// Writes a collection of strings to the file using the UTF-8 encoding, and closes the file.
		/// </summary>
		/// <param name="path">The file to write to.</param>
		/// <param name="contents">The lines to write to the file.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// <para>
		/// If the target file already exists, it is overwritten. It is not first truncated to zero bytes.
		/// </para>
		/// <para>
		/// If the target file does not exist, it is created.
		/// </para>
		/// </remarks>
		// Token: 0x0600030C RID: 780 RVA: 0x0000B8E8 File Offset: 0x00009AE8
		public void WriteAllLines(string path, IEnumerable<string> contents)
		{
			this.WriteAllLines(path, contents, Encoding.UTF8);
		}

		/// <summary>
		/// Write the specified string array to the file using the UTF-8 encoding, and closes the file.
		/// </summary>
		/// <param name="path">The file to write to.</param>
		/// <param name="contents">The string array to write to the file.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// <para>
		/// If the target file already exists, it is overwritten. It is not first truncated to zero bytes.
		/// </para>
		/// <para>
		/// If the target file does not exist, it is created.
		/// </para>
		/// </remarks>
		// Token: 0x0600030D RID: 781 RVA: 0x0000B8F7 File Offset: 0x00009AF7
		public void WriteAllLines(string path, string[] contents)
		{
			this.WriteAllLines(path, contents, Encoding.UTF8);
		}

		/// <summary>
		/// Writes a collection of strings to the file using the specified encoding, and closes the file.
		/// </summary>
		/// <param name="path">The file to write to.</param>
		/// <param name="contents">The lines to write to the file.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// <para>
		/// If the target file already exists, it is overwritten. It is not first truncated to zero bytes.
		/// </para>
		/// <para>
		/// If the target file does not exist, it is created.
		/// </para>
		/// </remarks>
		// Token: 0x0600030E RID: 782 RVA: 0x0000B908 File Offset: 0x00009B08
		public void WriteAllLines(string path, IEnumerable<string> contents, Encoding encoding)
		{
			using (StreamWriter streamWriter = this.CreateText(path, encoding))
			{
				foreach (string text in contents)
				{
					streamWriter.WriteLine(text);
				}
			}
		}

		/// <summary>
		/// Writes the specified string array to the file by using the specified encoding, and closes the file.
		/// </summary>
		/// <param name="path">The file to write to.</param>
		/// <param name="contents">The string array to write to the file.</param>
		/// <param name="encoding">An <see cref="T:System.Text.Encoding" /> object that represents the character encoding applied to the string array.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// <para>
		/// If the target file already exists, it is overwritten. It is not first truncated to zero bytes.
		/// </para>
		/// <para>
		/// If the target file does not exist, it is created.
		/// </para>
		/// </remarks>
		// Token: 0x0600030F RID: 783 RVA: 0x0000B970 File Offset: 0x00009B70
		public void WriteAllLines(string path, string[] contents, Encoding encoding)
		{
			using (StreamWriter streamWriter = this.CreateText(path, encoding))
			{
				foreach (string text in contents)
				{
					streamWriter.WriteLine(text);
				}
			}
		}

		/// <summary>
		/// Writes the specified string to the file using the UTF-8 encoding, and closes the file.
		/// </summary>
		/// <param name="path">The file to write to.</param>
		/// <param name="contents">The string to write to the file.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <para>
		/// If the target file already exists, it is overwritten. It is not first truncated to zero bytes.
		/// </para>
		/// <remarks>
		/// <para>
		/// If the target file already exists, it is overwritten. It is not first truncated to zero bytes.
		/// </para>
		/// <para>
		/// If the target file does not exist, it is created.
		/// </para>
		/// </remarks>
		// Token: 0x06000310 RID: 784 RVA: 0x0000B9C0 File Offset: 0x00009BC0
		public void WriteAllText(string path, string contents)
		{
			using (StreamWriter streamWriter = this.CreateText(path))
			{
				streamWriter.Write(contents);
			}
		}

		/// <summary>
		/// Writes the specified string to the file using the specified encoding, and closes the file.
		/// </summary>
		/// <param name="path">The file to write to.</param>
		/// <param name="contents">The string to write to the file.</param>
		/// <param name="encoding">The encoding to apply to the string.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		/// <remarks>
		/// <para>
		/// If the target file already exists, it is overwritten. It is not first truncated to zero bytes.
		/// </para>
		/// <para>
		/// If the target file does not exist, it is created.
		/// </para>
		/// </remarks>
		// Token: 0x06000311 RID: 785 RVA: 0x0000B9F8 File Offset: 0x00009BF8
		public void WriteAllText(string path, string contents, Encoding encoding)
		{
			using (StreamWriter streamWriter = this.CreateText(path, encoding))
			{
				streamWriter.Write(contents);
			}
		}

		/// <summary>
		/// Gets the <see cref="T:Renci.SshNet.Sftp.SftpFileAttributes" /> of the file on the path.
		/// </summary>
		/// <param name="path">The path to the file.</param>
		/// <returns>
		/// The <see cref="T:Renci.SshNet.Sftp.SftpFileAttributes" /> of the file on the path.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPathNotFoundException"><paramref name="path" /> was not found on the remote host.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x06000312 RID: 786 RVA: 0x0000BA34 File Offset: 0x00009C34
		public SftpFileAttributes GetAttributes(string path)
		{
			base.CheckDisposed();
			if (this._sftpSession == null)
			{
				throw new SshConnectionException("Client not connected.");
			}
			string canonicalPath = this._sftpSession.GetCanonicalPath(path);
			return this._sftpSession.RequestLStat(canonicalPath);
		}

		/// <summary>
		/// Sets the specified <see cref="T:Renci.SshNet.Sftp.SftpFileAttributes" /> of the file on the specified path.
		/// </summary>
		/// <param name="path">The path to the file.</param>
		/// <param name="fileAttributes">The desired <see cref="T:Renci.SshNet.Sftp.SftpFileAttributes" />.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client is not connected.</exception>
		/// <exception cref="T:System.ObjectDisposedException">The method was called after the client was disposed.</exception>
		// Token: 0x06000313 RID: 787 RVA: 0x0000BA74 File Offset: 0x00009C74
		public void SetAttributes(string path, SftpFileAttributes fileAttributes)
		{
			base.CheckDisposed();
			if (this._sftpSession == null)
			{
				throw new SshConnectionException("Client not connected.");
			}
			string canonicalPath = this._sftpSession.GetCanonicalPath(path);
			this._sftpSession.RequestSetStat(canonicalPath, fileAttributes);
		}

		/// <summary>
		/// Synchronizes the directories.
		/// </summary>
		/// <param name="sourcePath">The source path.</param>
		/// <param name="destinationPath">The destination path.</param>
		/// <param name="searchPattern">The search pattern.</param>
		/// <returns>
		/// A list of uploaded files.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="sourcePath" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="destinationPath" /> is <c>null</c> or contains only whitespace.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPathNotFoundException"><paramref name="destinationPath" /> was not found on the remote host.</exception>
		// Token: 0x06000314 RID: 788 RVA: 0x0000BAB4 File Offset: 0x00009CB4
		public IEnumerable<FileInfo> SynchronizeDirectories(string sourcePath, string destinationPath, string searchPattern)
		{
			if (sourcePath == null)
			{
				throw new ArgumentNullException("sourcePath");
			}
			if (destinationPath.IsNullOrWhiteSpace())
			{
				throw new ArgumentException("destinationPath");
			}
			return this.InternalSynchronizeDirectories(sourcePath, destinationPath, searchPattern, null);
		}

		/// <summary>
		/// Begins the synchronize directories.
		/// </summary>
		/// <param name="sourcePath">The source path.</param>
		/// <param name="destinationPath">The destination path.</param>
		/// <param name="searchPattern">The search pattern.</param>
		/// <param name="asyncCallback">The async callback.</param>
		/// <param name="state">The state.</param>
		/// <returns>
		/// An <see cref="T:System.IAsyncResult" /> that represents the asynchronous directory synchronization.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="sourcePath" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="destinationPath" /> is <c>null</c> or contains only whitespace.</exception>
		// Token: 0x06000315 RID: 789 RVA: 0x0000BAE4 File Offset: 0x00009CE4
		public IAsyncResult BeginSynchronizeDirectories(string sourcePath, string destinationPath, string searchPattern, AsyncCallback asyncCallback, object state)
		{
			if (sourcePath == null)
			{
				throw new ArgumentNullException("sourcePath");
			}
			if (destinationPath.IsNullOrWhiteSpace())
			{
				throw new ArgumentException("destDir");
			}
			SftpSynchronizeDirectoriesAsyncResult asyncResult = new SftpSynchronizeDirectoriesAsyncResult(asyncCallback, state);
			ThreadAbstraction.ExecuteThread(delegate
			{
				try
				{
					IEnumerable<FileInfo> enumerable = this.InternalSynchronizeDirectories(sourcePath, destinationPath, searchPattern, asyncResult);
					asyncResult.SetAsCompleted(enumerable, false);
				}
				catch (Exception ex)
				{
					asyncResult.SetAsCompleted(ex, false);
				}
			});
			return asyncResult;
		}

		/// <summary>
		/// Ends the synchronize directories.
		/// </summary>
		/// <param name="asyncResult">The async result.</param>
		/// <returns>
		/// A list of uploaded files.
		/// </returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.IAsyncResult" /> object did not come from the corresponding async method on this type.<para>-or-</para><see cref="M:Renci.SshNet.SftpClient.EndSynchronizeDirectories(System.IAsyncResult)" /> was called multiple times with the same <see cref="T:System.IAsyncResult" />.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SftpPathNotFoundException">The destination path was not found on the remote host.</exception>
		// Token: 0x06000316 RID: 790 RVA: 0x0000BB64 File Offset: 0x00009D64
		public IEnumerable<FileInfo> EndSynchronizeDirectories(IAsyncResult asyncResult)
		{
			SftpSynchronizeDirectoriesAsyncResult sftpSynchronizeDirectoriesAsyncResult = asyncResult as SftpSynchronizeDirectoriesAsyncResult;
			if (sftpSynchronizeDirectoriesAsyncResult == null || sftpSynchronizeDirectoriesAsyncResult.EndInvokeCalled)
			{
				throw new ArgumentException("Either the IAsyncResult object did not come from the corresponding async method on this type, or EndExecute was called multiple times with the same IAsyncResult.");
			}
			return sftpSynchronizeDirectoriesAsyncResult.EndInvoke();
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000BB94 File Offset: 0x00009D94
		private IEnumerable<FileInfo> InternalSynchronizeDirectories(string sourcePath, string destinationPath, string searchPattern, SftpSynchronizeDirectoriesAsyncResult asynchResult)
		{
			if (!Directory.Exists(sourcePath))
			{
				throw new FileNotFoundException(string.Format("Source directory not found: {0}", sourcePath));
			}
			List<FileInfo> list = new List<FileInfo>();
			List<FileInfo> list2 = FileSystemAbstraction.EnumerateFiles(new DirectoryInfo(sourcePath), searchPattern).ToList<FileInfo>();
			if (list2.Count == 0)
			{
				return list;
			}
			IEnumerable<SftpFile> enumerable = this.InternalListDirectory(destinationPath, null);
			Dictionary<string, SftpFile> dictionary = new Dictionary<string, SftpFile>();
			foreach (SftpFile sftpFile in enumerable)
			{
				if (!sftpFile.IsDirectory)
				{
					dictionary.Add(sftpFile.Name, sftpFile);
				}
			}
			foreach (FileInfo fileInfo in list2)
			{
				bool flag = !dictionary.ContainsKey(fileInfo.Name);
				if (!flag)
				{
					SftpFile sftpFile2 = dictionary[fileInfo.Name];
					flag = fileInfo.Length != sftpFile2.Length;
				}
				if (flag)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[] { destinationPath, fileInfo.Name });
					try
					{
						using (FileStream fileStream = File.OpenRead(fileInfo.FullName))
						{
							this.InternalUploadFile(fileStream, text, Flags.Write | Flags.CreateNewOrOpen | Flags.Truncate, null, null);
						}
						list.Add(fileInfo);
						if (asynchResult != null)
						{
							asynchResult.Update(list.Count);
						}
					}
					catch (Exception ex)
					{
						throw new Exception(string.Format("Failed to upload {0} to {1}", fileInfo.FullName, text), ex);
					}
				}
			}
			return list;
		}

		/// <summary>
		/// Internals the list directory.
		/// </summary>
		/// <param name="path">The path.</param>
		/// <param name="listCallback">The list callback.</param>
		/// <returns>
		/// A list of files in the specfied directory.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="path" /> is <b>null</b>.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client not connected.</exception>
		// Token: 0x06000318 RID: 792 RVA: 0x0000BD58 File Offset: 0x00009F58
		private IEnumerable<SftpFile> InternalListDirectory(string path, Action<int> listCallback)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (this._sftpSession == null)
			{
				throw new SshConnectionException("Client not connected.");
			}
			string canonicalPath = this._sftpSession.GetCanonicalPath(path);
			byte[] array = this._sftpSession.RequestOpenDir(canonicalPath, false);
			string basePath = canonicalPath;
			if (!basePath.EndsWith("/"))
			{
				basePath = string.Format("{0}/", canonicalPath);
			}
			List<SftpFile> result = new List<SftpFile>();
			for (KeyValuePair<string, SftpFileAttributes>[] array2 = this._sftpSession.RequestReadDir(array); array2 != null; array2 = this._sftpSession.RequestReadDir(array))
			{
				result.AddRange(array2.Select<KeyValuePair<string, SftpFileAttributes>, SftpFile>((KeyValuePair<string, SftpFileAttributes> f) => new SftpFile(this._sftpSession, string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[] { basePath, f.Key }), f.Value)));
				if (listCallback != null)
				{
					ThreadAbstraction.ExecuteThread(delegate
					{
						listCallback(result.Count);
					});
				}
			}
			this._sftpSession.RequestClose(array);
			return result;
		}

		/// <summary>
		/// Internals the download file.
		/// </summary>
		/// <param name="path">The path.</param>
		/// <param name="output">The output.</param>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> that references the asynchronous request.</param>
		/// <param name="downloadCallback">The download callback.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="output" /> is <b>null</b>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="path" /> is <b>null</b> or contains whitespace.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client not connected.</exception>
		// Token: 0x06000319 RID: 793 RVA: 0x0000BE54 File Offset: 0x0000A054
		private void InternalDownloadFile(string path, Stream output, SftpDownloadAsyncResult asyncResult, Action<ulong> downloadCallback)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			if (path.IsNullOrWhiteSpace())
			{
				throw new ArgumentException("path");
			}
			if (this._sftpSession == null)
			{
				throw new SshConnectionException("Client not connected.");
			}
			string canonicalPath = this._sftpSession.GetCanonicalPath(path);
			byte[] array = this._sftpSession.RequestOpen(canonicalPath, Flags.Read, false);
			ulong num = 0UL;
			uint num2 = this._sftpSession.CalculateOptimalReadLength(this._bufferSize);
			byte[] array2 = this._sftpSession.RequestRead(array, num, num2);
			while (array2.Length != 0 && (asyncResult == null || !asyncResult.IsDownloadCanceled))
			{
				output.Write(array2, 0, array2.Length);
				output.Flush();
				num += (ulong)((long)array2.Length);
				if (downloadCallback != null)
				{
					ulong downloadOffset = num;
					ThreadAbstraction.ExecuteThread(delegate
					{
						downloadCallback(downloadOffset);
					});
				}
				array2 = this._sftpSession.RequestRead(array, num, num2);
			}
			this._sftpSession.RequestClose(array);
		}

		/// <summary>
		/// Internals the upload file.
		/// </summary>
		/// <param name="input">The input.</param>
		/// <param name="path">The path.</param>
		/// <param name="flags">The flags.</param>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> that references the asynchronous request.</param>
		/// <param name="uploadCallback">The upload callback.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="input" /> is <b>null</b>.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="path" /> is <b>null</b> or contains whitespace.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">Client not connected.</exception>
		// Token: 0x0600031A RID: 794 RVA: 0x0000BF5C File Offset: 0x0000A15C
		private void InternalUploadFile(Stream input, string path, Flags flags, SftpUploadAsyncResult asyncResult, Action<ulong> uploadCallback)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (path.IsNullOrWhiteSpace())
			{
				throw new ArgumentException("path");
			}
			if (this._sftpSession == null)
			{
				throw new SshConnectionException("Client not connected.");
			}
			string canonicalPath = this._sftpSession.GetCanonicalPath(path);
			byte[] array = this._sftpSession.RequestOpen(canonicalPath, flags, false);
			ulong num = 0UL;
			byte[] array2 = new byte[this._sftpSession.CalculateOptimalWriteLength(this._bufferSize, array)];
			int num2 = input.Read(array2, 0, array2.Length);
			int expectedResponses = 0;
			AutoResetEvent responseReceivedWaitHandle = new AutoResetEvent(false);
			while (asyncResult == null || !asyncResult.IsUploadCanceled)
			{
				if (num2 > 0)
				{
					ulong writtenBytes = num + (ulong)((long)num2);
					Action <>9__1;
					this._sftpSession.RequestWrite(array, num, array2, num2, null, delegate(SftpStatusResponse s)
					{
						if (s.StatusCode == StatusCodes.Ok)
						{
							Interlocked.Decrement(ref expectedResponses);
							responseReceivedWaitHandle.Set();
							if (uploadCallback != null)
							{
								Action action;
								if ((action = <>9__1) == null)
								{
									action = (<>9__1 = delegate
									{
										uploadCallback(writtenBytes);
									});
								}
								ThreadAbstraction.ExecuteThread(action);
							}
						}
					});
					Interlocked.Increment(ref expectedResponses);
					num += (ulong)((long)num2);
					num2 = input.Read(array2, 0, array2.Length);
				}
				else if (expectedResponses > 0)
				{
					this._sftpSession.WaitOnHandle(responseReceivedWaitHandle, this.OperationTimeout);
				}
				if (expectedResponses <= 0 && num2 <= 0)
				{
					break;
				}
			}
			this._sftpSession.RequestClose(array);
		}

		/// <summary>
		/// Called when client is connected to the server.
		/// </summary>
		// Token: 0x0600031B RID: 795 RVA: 0x0000C0BD File Offset: 0x0000A2BD
		protected override void OnConnected()
		{
			base.OnConnected();
			this._sftpSession = base.ServiceFactory.CreateSftpSession(base.Session, this.OperationTimeout, base.ConnectionInfo.Encoding);
			this._sftpSession.Connect();
		}

		/// <summary>
		/// Called when client is disconnecting from the server.
		/// </summary>
		// Token: 0x0600031C RID: 796 RVA: 0x0000C0F8 File Offset: 0x0000A2F8
		protected override void OnDisconnecting()
		{
			base.OnDisconnecting();
			if (this._sftpSession != null)
			{
				this._sftpSession.Disconnect();
				this._sftpSession.Dispose();
				this._sftpSession = null;
			}
		}

		/// <summary>
		/// Releases unmanaged and - optionally - managed resources
		/// </summary>
		/// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
		// Token: 0x0600031D RID: 797 RVA: 0x0000C125 File Offset: 0x0000A325
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing && this._sftpSession != null)
			{
				this._sftpSession.Dispose();
				this._sftpSession = null;
			}
		}

		/// <summary>
		/// Holds the <see cref="T:Renci.SshNet.Sftp.ISftpSession" /> instance that is used to communicate to the
		/// SFTP server.
		/// </summary>
		// Token: 0x040000DD RID: 221
		private ISftpSession _sftpSession;

		/// <summary>
		/// Holds the operation timeout.
		/// </summary>
		// Token: 0x040000DE RID: 222
		private TimeSpan _operationTimeout;

		/// <summary>
		/// Holds the size of the buffer.
		/// </summary>
		// Token: 0x040000DF RID: 223
		private uint _bufferSize;
	}
}
