using System;

namespace System.IO
{
	/// <summary>Contains information on the change that occurred.</summary>
	// Token: 0x02000405 RID: 1029
	public struct WaitForChangedResult
	{
		// Token: 0x06002694 RID: 9876 RVA: 0x000B1B97 File Offset: 0x000AFD97
		internal WaitForChangedResult(WatcherChangeTypes changeType, string name, bool timedOut)
		{
			this = new WaitForChangedResult(changeType, name, null, timedOut);
		}

		// Token: 0x06002695 RID: 9877 RVA: 0x000B1BA3 File Offset: 0x000AFDA3
		internal WaitForChangedResult(WatcherChangeTypes changeType, string name, string oldName, bool timedOut)
		{
			this.changeType = changeType;
			this.name = name;
			this.oldName = oldName;
			this.timedOut = timedOut;
		}

		/// <summary>Gets or sets the type of change that occurred.</summary>
		/// <returns>One of the <see cref="T:System.IO.WatcherChangeTypes" /> values.</returns>
		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06002696 RID: 9878 RVA: 0x000B1BC2 File Offset: 0x000AFDC2
		// (set) Token: 0x06002697 RID: 9879 RVA: 0x000B1BCA File Offset: 0x000AFDCA
		public WatcherChangeTypes ChangeType
		{
			get
			{
				return this.changeType;
			}
			set
			{
				this.changeType = value;
			}
		}

		/// <summary>Gets or sets the name of the file or directory that changed.</summary>
		/// <returns>The name of the file or directory that changed.</returns>
		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06002698 RID: 9880 RVA: 0x000B1BD3 File Offset: 0x000AFDD3
		// (set) Token: 0x06002699 RID: 9881 RVA: 0x000B1BDB File Offset: 0x000AFDDB
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		/// <summary>Gets or sets the original name of the file or directory that was renamed.</summary>
		/// <returns>The original name of the file or directory that was renamed.</returns>
		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x0600269A RID: 9882 RVA: 0x000B1BE4 File Offset: 0x000AFDE4
		// (set) Token: 0x0600269B RID: 9883 RVA: 0x000B1BEC File Offset: 0x000AFDEC
		public string OldName
		{
			get
			{
				return this.oldName;
			}
			set
			{
				this.oldName = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the wait operation timed out.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="M:System.IO.FileSystemWatcher.WaitForChanged(System.IO.WatcherChangeTypes)" /> method timed out; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x0600269C RID: 9884 RVA: 0x000B1BF5 File Offset: 0x000AFDF5
		// (set) Token: 0x0600269D RID: 9885 RVA: 0x000B1BFD File Offset: 0x000AFDFD
		public bool TimedOut
		{
			get
			{
				return this.timedOut;
			}
			set
			{
				this.timedOut = value;
			}
		}

		// Token: 0x040020CE RID: 8398
		private WatcherChangeTypes changeType;

		// Token: 0x040020CF RID: 8399
		private string name;

		// Token: 0x040020D0 RID: 8400
		private string oldName;

		// Token: 0x040020D1 RID: 8401
		private bool timedOut;

		// Token: 0x040020D2 RID: 8402
		internal static readonly WaitForChangedResult TimedOutResult = new WaitForChangedResult((WatcherChangeTypes)0, null, true);
	}
}
