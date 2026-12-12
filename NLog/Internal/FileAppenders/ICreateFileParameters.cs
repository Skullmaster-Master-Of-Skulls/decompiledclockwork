using System;
using NLog.Targets;

namespace NLog.Internal.FileAppenders
{
	/// <summary>
	/// Interface that provides parameters for create file function.
	/// </summary>
	// Token: 0x02000088 RID: 136
	internal interface ICreateFileParameters
	{
		/// <summary>
		/// Gets or sets the delay in milliseconds to wait before attempting to write to the file again.
		/// </summary>
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000482 RID: 1154
		int ConcurrentWriteAttemptDelay { get; }

		/// <summary>
		/// Gets or sets the number of times the write is appended on the file before NLog
		/// discards the log message.
		/// </summary>
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000483 RID: 1155
		int ConcurrentWriteAttempts { get; }

		/// <summary>
		/// Gets or sets a value indicating whether concurrent writes to the log file by multiple processes on the same host.
		/// </summary>
		/// <remarks>
		/// This makes multi-process logging possible. NLog uses a special technique
		/// that lets it keep the files open for writing.
		/// </remarks>
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000484 RID: 1156
		bool ConcurrentWrites { get; }

		/// <summary>
		/// Gets or sets a value indicating whether to create directories if they do not exist.
		/// </summary>
		/// <remarks>
		/// Setting this to false may improve performance a bit, but you'll receive an error
		/// when attempting to write to a directory that's not present.
		/// </remarks>
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000485 RID: 1157
		bool CreateDirs { get; }

		/// <summary>
		/// Gets or sets a value indicating whether to enable log file(s) to be deleted.
		/// </summary>
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000486 RID: 1158
		bool EnableFileDelete { get; }

		/// <summary>
		/// Gets or sets the log file buffer size in bytes.
		/// </summary>
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000487 RID: 1159
		int BufferSize { get; }

		/// <summary>
		/// Gets or set a value indicating whether a managed file stream is forced, instead of used the native implementation.
		/// </summary>
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000488 RID: 1160
		bool ForceManaged { get; }

		/// <summary>
		/// Gets or sets the file attributes (Windows only).
		/// </summary>
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000489 RID: 1161
		Win32FileAttributes FileAttributes { get; }
	}
}
