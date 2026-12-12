using System;
using System.Collections.Generic;
using System.Threading;
using Renci.SshNet.Sftp.Responses;

namespace Renci.SshNet.Sftp
{
	// Token: 0x02000031 RID: 49
	internal interface ISftpSession : ISubsystemSession, IDisposable
	{
		/// <summary>
		/// Gets the SFTP protocol version.
		/// </summary>
		/// <value>
		/// The SFTP protocol version.
		/// </value>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060003CA RID: 970
		uint ProtocolVersion { get; }

		/// <summary>
		/// Gets the remote working directory.
		/// </summary>
		/// <value>
		/// The remote working directory.
		/// </value>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060003CB RID: 971
		string WorkingDirectory { get; }

		/// <summary>
		/// Changes the current working directory to the specified path.
		/// </summary>
		/// <param name="path">The new working directory.</param>
		// Token: 0x060003CC RID: 972
		void ChangeDirectory(string path);

		/// <summary>
		/// Resolves a given path into an absolute path on the server.
		/// </summary>
		/// <param name="path">The path to resolve.</param>
		/// <returns>
		/// The absolute path.
		/// </returns>
		// Token: 0x060003CD RID: 973
		string GetCanonicalPath(string path);

		/// <summary>
		/// Performs SSH_FXP_FSTAT request.
		/// </summary>
		/// <param name="handle">The handle.</param>
		/// <returns>
		/// File attributes
		/// </returns>
		// Token: 0x060003CE RID: 974
		SftpFileAttributes RequestFStat(byte[] handle);

		/// <summary>
		/// Performs SSH_FXP_LSTAT request.
		/// </summary>
		/// <param name="path">The path.</param>
		/// <returns>
		/// File attributes
		/// </returns>
		// Token: 0x060003CF RID: 975
		SftpFileAttributes RequestLStat(string path);

		/// <summary>
		/// Performs SSH_FXP_MKDIR request.
		/// </summary>
		/// <param name="path">The path.</param>
		// Token: 0x060003D0 RID: 976
		void RequestMkDir(string path);

		/// <summary>
		/// Performs SSH_FXP_OPEN request
		/// </summary>
		/// <param name="path">The path.</param>
		/// <param name="flags">The flags.</param>
		/// <param name="nullOnError">if set to <c>true</c> returns <c>null</c> instead of throwing an exception.</param>
		/// <returns>File handle.</returns>
		// Token: 0x060003D1 RID: 977
		byte[] RequestOpen(string path, Flags flags, bool nullOnError = false);

		/// <summary>
		/// Performs SSH_FXP_OPENDIR request
		/// </summary>
		/// <param name="path">The path.</param>
		/// <param name="nullOnError">if set to <c>true</c> returns null instead of throwing an exception.</param>
		/// <returns>File handle.</returns>
		// Token: 0x060003D2 RID: 978
		byte[] RequestOpenDir(string path, bool nullOnError = false);

		/// <summary>
		/// Performs posix-rename@openssh.com extended request.
		/// </summary>
		/// <param name="oldPath">The old path.</param>
		/// <param name="newPath">The new path.</param>
		// Token: 0x060003D3 RID: 979
		void RequestPosixRename(string oldPath, string newPath);

		/// <summary>
		/// Performs SSH_FXP_READ request.
		/// </summary>
		/// <param name="handle">The handle.</param>
		/// <param name="offset">The offset.</param>
		/// <param name="length">The length.</param>
		/// <returns>data array; null if EOF</returns>
		// Token: 0x060003D4 RID: 980
		byte[] RequestRead(byte[] handle, ulong offset, uint length);

		/// <summary>
		/// Performs SSH_FXP_READDIR request
		/// </summary>
		/// <param name="handle">The handle.</param>
		/// <returns></returns>
		// Token: 0x060003D5 RID: 981
		KeyValuePair<string, SftpFileAttributes>[] RequestReadDir(byte[] handle);

		/// <summary>
		/// Performs SSH_FXP_REMOVE request.
		/// </summary>
		/// <param name="path">The path.</param>
		// Token: 0x060003D6 RID: 982
		void RequestRemove(string path);

		/// <summary>
		/// Performs SSH_FXP_RENAME request.
		/// </summary>
		/// <param name="oldPath">The old path.</param>
		/// <param name="newPath">The new path.</param>
		// Token: 0x060003D7 RID: 983
		void RequestRename(string oldPath, string newPath);

		/// <summary>
		/// Performs SSH_FXP_RMDIR request.
		/// </summary>
		/// <param name="path">The path.</param>
		// Token: 0x060003D8 RID: 984
		void RequestRmDir(string path);

		/// <summary>
		/// Performs SSH_FXP_SETSTAT request.
		/// </summary>
		/// <param name="path">The path.</param>
		/// <param name="attributes">The attributes.</param>
		// Token: 0x060003D9 RID: 985
		void RequestSetStat(string path, SftpFileAttributes attributes);

		/// <summary>
		/// Performs statvfs@openssh.com extended request.
		/// </summary>
		/// <param name="path">The path.</param>
		/// <param name="nullOnError">if set to <c>true</c> [null on error].</param>
		/// <returns></returns>
		// Token: 0x060003DA RID: 986
		SftpFileSytemInformation RequestStatVfs(string path, bool nullOnError = false);

		/// <summary>
		/// Performs SSH_FXP_SYMLINK request.
		/// </summary>
		/// <param name="linkpath">The linkpath.</param>
		/// <param name="targetpath">The targetpath.</param>
		// Token: 0x060003DB RID: 987
		void RequestSymLink(string linkpath, string targetpath);

		/// <summary>
		/// Performs SSH_FXP_FSETSTAT request.
		/// </summary>
		/// <param name="handle">The handle.</param>
		/// <param name="attributes">The attributes.</param>
		// Token: 0x060003DC RID: 988
		void RequestFSetStat(byte[] handle, SftpFileAttributes attributes);

		/// <summary>
		/// Performs SSH_FXP_WRITE request.
		/// </summary>
		/// <param name="handle">The handle.</param>
		/// <param name="offset">The offset.</param>
		/// <param name="data">The data to send.</param>
		/// <param name="length">The number of bytes of <paramref name="data" /> to send.</param>
		/// <param name="wait">The wait event handle if needed.</param>
		/// <param name="writeCompleted">The callback to invoke when the write has completed.</param>
		// Token: 0x060003DD RID: 989
		void RequestWrite(byte[] handle, ulong offset, byte[] data, int length, AutoResetEvent wait, Action<SftpStatusResponse> writeCompleted = null);

		/// <summary>
		/// Performs SSH_FXP_CLOSE request.
		/// </summary>
		/// <param name="handle">The handle.</param>
		// Token: 0x060003DE RID: 990
		void RequestClose(byte[] handle);

		/// <summary>
		/// Calculates the optimal size of the buffer to read data from the channel.
		/// </summary>
		/// <param name="bufferSize">The buffer size configured on the client.</param>
		/// <returns>
		/// The optimal size of the buffer to read data from the channel.
		/// </returns>
		// Token: 0x060003DF RID: 991
		uint CalculateOptimalReadLength(uint bufferSize);

		/// <summary>
		/// Calculates the optimal size of the buffer to write data on the channel.
		/// </summary>
		/// <param name="bufferSize">The buffer size configured on the client.</param>
		/// <param name="handle">The file handle.</param>
		/// <returns>
		/// The optimal size of the buffer to write data on the channel.
		/// </returns>
		/// <remarks>
		/// Currently, we do not take the remote window size into account.
		/// </remarks>
		// Token: 0x060003E0 RID: 992
		uint CalculateOptimalWriteLength(uint bufferSize, byte[] handle);
	}
}
