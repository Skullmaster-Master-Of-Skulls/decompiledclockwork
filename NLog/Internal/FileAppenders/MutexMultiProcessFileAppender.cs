using System;
using System.IO;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;
using NLog.Common;

namespace NLog.Internal.FileAppenders
{
	/// <summary>
	/// Provides a multiprocess-safe atomic file appends while
	/// keeping the files open.
	/// </summary>
	/// <remarks>
	/// On Unix you can get all the appends to be atomic, even when multiple 
	/// processes are trying to write to the same file, because setting the file
	/// pointer to the end of the file and appending can be made one operation.
	/// On Win32 we need to maintain some synchronization between processes
	/// (global named mutex is used for this)
	/// </remarks>
	// Token: 0x02000089 RID: 137
	[SecuritySafeCritical]
	internal class MutexMultiProcessFileAppender : BaseFileAppender
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Internal.FileAppenders.MutexMultiProcessFileAppender" /> class.
		/// </summary>
		/// <param name="fileName">Name of the file.</param>
		/// <param name="parameters">The parameters.</param>
		// Token: 0x0600048A RID: 1162 RVA: 0x0000A0D8 File Offset: 0x000082D8
		public MutexMultiProcessFileAppender(string fileName, ICreateFileParameters parameters)
			: base(fileName, parameters)
		{
			try
			{
				this.mutex = MutexMultiProcessFileAppender.CreateSharableMutex(MutexMultiProcessFileAppender.GetMutexName(fileName));
				this.fileStream = base.CreateFileStream(true);
			}
			catch
			{
				if (this.mutex != null)
				{
					this.mutex.Close();
					this.mutex = null;
				}
				if (this.fileStream != null)
				{
					this.fileStream.Close();
					this.fileStream = null;
				}
				throw;
			}
		}

		/// <summary>
		/// Writes the specified bytes.
		/// </summary>
		/// <param name="bytes">The bytes to be written.</param>
		// Token: 0x0600048B RID: 1163 RVA: 0x0000A154 File Offset: 0x00008354
		public override void Write(byte[] bytes)
		{
			if (this.mutex == null)
			{
				return;
			}
			try
			{
				this.mutex.WaitOne();
			}
			catch (AbandonedMutexException)
			{
			}
			try
			{
				this.fileStream.Seek(0L, SeekOrigin.End);
				this.fileStream.Write(bytes, 0, bytes.Length);
				this.fileStream.Flush();
				base.FileTouched();
			}
			finally
			{
				this.mutex.ReleaseMutex();
			}
		}

		/// <summary>
		/// Closes this instance.
		/// </summary>
		// Token: 0x0600048C RID: 1164 RVA: 0x0000A1D8 File Offset: 0x000083D8
		public override void Close()
		{
			InternalLogger.Trace("Closing '{0}'", new object[] { base.FileName });
			if (this.mutex != null)
			{
				this.mutex.Close();
			}
			if (this.fileStream != null)
			{
				this.fileStream.Close();
			}
			this.mutex = null;
			this.fileStream = null;
			base.FileTouched();
		}

		/// <summary>
		/// Flushes this instance.
		/// </summary>
		// Token: 0x0600048D RID: 1165 RVA: 0x0000A23A File Offset: 0x0000843A
		public override void Flush()
		{
		}

		/// <summary>
		/// Gets the file info.
		/// </summary>
		/// <returns>The file characteristics, if the file information was retrieved successfully, otherwise null.</returns>
		// Token: 0x0600048E RID: 1166 RVA: 0x0000A23C File Offset: 0x0000843C
		public override FileCharacteristics GetFileCharacteristics()
		{
			return FileCharacteristicsHelper.Helper.GetFileCharacteristics(base.FileName, this.fileStream.SafeFileHandle.DangerousGetHandle());
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0000A260 File Offset: 0x00008460
		private static Mutex CreateSharableMutex(string name)
		{
			MutexSecurity mutexSecurity = new MutexSecurity();
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.WorldSid, null);
			mutexSecurity.AddAccessRule(new MutexAccessRule(securityIdentifier, MutexRights.FullControl, AccessControlType.Allow));
			bool flag;
			return new Mutex(false, name, out flag, mutexSecurity);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0000A298 File Offset: 0x00008498
		private static string GetMutexName(string fileName)
		{
			string text = Path.GetFullPath(fileName).ToLowerInvariant();
			text = text.Replace('\\', '/');
			if ("Global\\NLog-FileLock-".Length + text.Length <= 260)
			{
				return "Global\\NLog-FileLock-" + text;
			}
			string text2;
			using (MD5 md = MD5.Create())
			{
				byte[] array = md.ComputeHash(Encoding.UTF8.GetBytes(text));
				text2 = Convert.ToBase64String(array);
			}
			int num = text.Length - (260 - "Global\\NLog-FileLock-".Length - text2.Length);
			return "Global\\NLog-FileLock-" + text2 + text.Substring(num);
		}

		// Token: 0x040000F0 RID: 240
		public static readonly IFileAppenderFactory TheFactory = new MutexMultiProcessFileAppender.Factory();

		// Token: 0x040000F1 RID: 241
		private FileStream fileStream;

		// Token: 0x040000F2 RID: 242
		private Mutex mutex;

		/// <summary>
		/// Factory class.
		/// </summary>
		// Token: 0x0200008A RID: 138
		private class Factory : IFileAppenderFactory
		{
			/// <summary>
			/// Opens the appender for given file name and parameters.
			/// </summary>
			/// <param name="fileName">Name of the file.</param>
			/// <param name="parameters">Creation parameters.</param>
			/// <returns>
			/// Instance of <see cref="T:NLog.Internal.FileAppenders.BaseFileAppender" /> which can be used to write to the file.
			/// </returns>
			// Token: 0x06000492 RID: 1170 RVA: 0x0000A35C File Offset: 0x0000855C
			BaseFileAppender IFileAppenderFactory.Open(string fileName, ICreateFileParameters parameters)
			{
				return new MutexMultiProcessFileAppender(fileName, parameters);
			}
		}
	}
}
