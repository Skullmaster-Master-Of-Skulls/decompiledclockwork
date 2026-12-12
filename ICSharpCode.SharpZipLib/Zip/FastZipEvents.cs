using System;
using ICSharpCode.SharpZipLib.Core;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// FastZipEvents supports all events applicable to <see cref="T:ICSharpCode.SharpZipLib.Zip.FastZip">FastZip</see> operations.
	/// </summary>
	// Token: 0x02000058 RID: 88
	public class FastZipEvents
	{
		/// <summary>
		/// Raise the <see cref="F:ICSharpCode.SharpZipLib.Zip.FastZipEvents.DirectoryFailure">directory failure</see> event.
		/// </summary>
		/// <param name="directory">The directory causing the failure.</param>
		/// <param name="e">The exception for this event.</param>
		/// <returns>A boolean indicating if execution should continue or not.</returns>
		// Token: 0x060003BD RID: 957 RVA: 0x00015858 File Offset: 0x00014858
		public bool OnDirectoryFailure(string directory, Exception e)
		{
			bool flag = false;
			DirectoryFailureHandler directoryFailure = this.DirectoryFailure;
			if (directoryFailure != null)
			{
				ScanFailureEventArgs e2 = new ScanFailureEventArgs(directory, e);
				directoryFailure(this, e2);
				flag = e2.ContinueRunning;
			}
			return flag;
		}

		/// <summary>
		/// Fires the <see cref="F:ICSharpCode.SharpZipLib.Zip.FastZipEvents.FileFailure"> file failure handler delegate</see>.
		/// </summary>
		/// <param name="file">The file causing the failure.</param>
		/// <param name="e">The exception for this failure.</param>
		/// <returns>A boolean indicating if execution should continue or not.</returns>
		// Token: 0x060003BE RID: 958 RVA: 0x0001588C File Offset: 0x0001488C
		public bool OnFileFailure(string file, Exception e)
		{
			FileFailureHandler fileFailure = this.FileFailure;
			bool flag = fileFailure != null;
			if (flag)
			{
				ScanFailureEventArgs e2 = new ScanFailureEventArgs(file, e);
				fileFailure(this, e2);
				flag = e2.ContinueRunning;
			}
			return flag;
		}

		/// <summary>
		/// Fires the <see cref="F:ICSharpCode.SharpZipLib.Zip.FastZipEvents.ProcessFile">ProcessFile delegate</see>.
		/// </summary>
		/// <param name="file">The file being processed.</param>
		/// <returns>A boolean indicating if execution should continue or not.</returns>
		// Token: 0x060003BF RID: 959 RVA: 0x000158C4 File Offset: 0x000148C4
		public bool OnProcessFile(string file)
		{
			bool flag = true;
			ProcessFileHandler processFile = this.ProcessFile;
			if (processFile != null)
			{
				ScanEventArgs e = new ScanEventArgs(file);
				processFile(this, e);
				flag = e.ContinueRunning;
			}
			return flag;
		}

		/// <summary>
		/// Fires the <see cref="F:ICSharpCode.SharpZipLib.Zip.FastZipEvents.CompletedFile" /> delegate
		/// </summary>
		/// <param name="file">The file whose processing has been completed.</param>
		/// <returns>A boolean indicating if execution should continue or not.</returns>
		// Token: 0x060003C0 RID: 960 RVA: 0x000158F4 File Offset: 0x000148F4
		public bool OnCompletedFile(string file)
		{
			bool flag = true;
			CompletedFileHandler completedFile = this.CompletedFile;
			if (completedFile != null)
			{
				ScanEventArgs e = new ScanEventArgs(file);
				completedFile(this, e);
				flag = e.ContinueRunning;
			}
			return flag;
		}

		/// <summary>
		/// Fires the <see cref="F:ICSharpCode.SharpZipLib.Zip.FastZipEvents.ProcessDirectory">process directory</see> delegate.
		/// </summary>
		/// <param name="directory">The directory being processed.</param>
		/// <param name="hasMatchingFiles">Flag indicating if the directory has matching files as determined by the current filter.</param>
		/// <returns>A <see cref="T:System.Boolean" /> of true if the operation should continue; false otherwise.</returns>
		// Token: 0x060003C1 RID: 961 RVA: 0x00015924 File Offset: 0x00014924
		public bool OnProcessDirectory(string directory, bool hasMatchingFiles)
		{
			bool flag = true;
			ProcessDirectoryHandler processDirectory = this.ProcessDirectory;
			if (processDirectory != null)
			{
				DirectoryEventArgs e = new DirectoryEventArgs(directory, hasMatchingFiles);
				processDirectory(this, e);
				flag = e.ContinueRunning;
			}
			return flag;
		}

		/// <summary>
		/// The minimum timespan between <see cref="F:ICSharpCode.SharpZipLib.Zip.FastZipEvents.Progress" /> events.
		/// </summary>
		/// <value>The minimum period of time between <see cref="F:ICSharpCode.SharpZipLib.Zip.FastZipEvents.Progress" /> events.</value>
		/// <seealso cref="F:ICSharpCode.SharpZipLib.Zip.FastZipEvents.Progress" />
		/// <remarks>The default interval is three seconds.</remarks>
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x00015955 File Offset: 0x00014955
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x0001595D File Offset: 0x0001495D
		public TimeSpan ProgressInterval
		{
			get
			{
				return this.progressInterval_;
			}
			set
			{
				this.progressInterval_ = value;
			}
		}

		/// <summary>
		/// Delegate to invoke when processing directories.
		/// </summary>
		// Token: 0x040002AA RID: 682
		public ProcessDirectoryHandler ProcessDirectory;

		/// <summary>
		/// Delegate to invoke when processing files.
		/// </summary>
		// Token: 0x040002AB RID: 683
		public ProcessFileHandler ProcessFile;

		/// <summary>
		/// Delegate to invoke during processing of files.
		/// </summary>
		// Token: 0x040002AC RID: 684
		public ProgressHandler Progress;

		/// <summary>
		/// Delegate to invoke when processing for a file has been completed.
		/// </summary>
		// Token: 0x040002AD RID: 685
		public CompletedFileHandler CompletedFile;

		/// <summary>
		/// Delegate to invoke when processing directory failures.
		/// </summary>
		// Token: 0x040002AE RID: 686
		public DirectoryFailureHandler DirectoryFailure;

		/// <summary>
		/// Delegate to invoke when processing file failures.
		/// </summary>
		// Token: 0x040002AF RID: 687
		public FileFailureHandler FileFailure;

		// Token: 0x040002B0 RID: 688
		private TimeSpan progressInterval_ = TimeSpan.FromSeconds(3.0);
	}
}
