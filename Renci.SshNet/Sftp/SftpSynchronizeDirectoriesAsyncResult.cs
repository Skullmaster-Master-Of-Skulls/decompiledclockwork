using System;
using System.Collections.Generic;
using System.IO;
using Renci.SshNet.Common;

namespace Renci.SshNet.Sftp
{
	/// <summary>
	/// Encapsulates the results of an asynchronous directory synchronization operation.
	/// </summary>
	// Token: 0x0200003C RID: 60
	public class SftpSynchronizeDirectoriesAsyncResult : AsyncResult<IEnumerable<FileInfo>>
	{
		/// <summary>
		/// Gets the number of files read so far.
		/// </summary>
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x00011F58 File Offset: 0x00010158
		// (set) Token: 0x060004C1 RID: 1217 RVA: 0x00011F60 File Offset: 0x00010160
		public int FilesRead { get; private set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Sftp.SftpListDirectoryAsyncResult" /> class.
		/// </summary>
		/// <param name="asyncCallback">The async callback.</param>
		/// <param name="state">The state.</param>
		// Token: 0x060004C2 RID: 1218 RVA: 0x00011F69 File Offset: 0x00010169
		public SftpSynchronizeDirectoriesAsyncResult(AsyncCallback asyncCallback, object state)
			: base(asyncCallback, state)
		{
		}

		/// <summary>
		/// Updates asynchronous operation status information.
		/// </summary>
		/// <param name="filesRead">The files read.</param>
		// Token: 0x060004C3 RID: 1219 RVA: 0x00011F73 File Offset: 0x00010173
		internal void Update(int filesRead)
		{
			this.FilesRead = filesRead;
		}
	}
}
