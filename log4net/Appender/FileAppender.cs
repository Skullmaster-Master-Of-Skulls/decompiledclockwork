using System;
using System.IO;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using log4net.Core;
using log4net.Layout;
using log4net.Util;

namespace log4net.Appender
{
	/// <summary>
	/// Appends logging events to a file.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Logging events are sent to the file specified by
	/// the <see cref="P:log4net.Appender.FileAppender.File" /> property.
	/// </para>
	/// <para>
	/// The file can be opened in either append or overwrite mode 
	/// by specifying the <see cref="P:log4net.Appender.FileAppender.AppendToFile" /> property.
	/// If the file path is relative it is taken as relative from 
	/// the application base directory. The file encoding can be
	/// specified by setting the <see cref="P:log4net.Appender.FileAppender.Encoding" /> property.
	/// </para>
	/// <para>
	/// The layout's <see cref="P:log4net.Layout.ILayout.Header" /> and <see cref="P:log4net.Layout.ILayout.Footer" />
	/// values will be written each time the file is opened and closed
	/// respectively. If the <see cref="P:log4net.Appender.FileAppender.AppendToFile" /> property is <see langword="true" />
	/// then the file may contain multiple copies of the header and footer.
	/// </para>
	/// <para>
	/// This appender will first try to open the file for writing when <see cref="M:log4net.Appender.FileAppender.ActivateOptions" />
	/// is called. This will typically be during configuration.
	/// If the file cannot be opened for writing the appender will attempt
	/// to open the file again each time a message is logged to the appender.
	/// If the file cannot be opened for writing when a message is logged then
	/// the message will be discarded by this appender.
	/// </para>
	/// <para>
	/// The <see cref="T:log4net.Appender.FileAppender" /> supports pluggable file locking models via
	/// the <see cref="P:log4net.Appender.FileAppender.LockingModel" /> property.
	/// The default behavior, implemented by <see cref="T:log4net.Appender.FileAppender.ExclusiveLock" /> 
	/// is to obtain an exclusive write lock on the file until this appender is closed.
	/// The alternative models only hold a
	/// write lock while the appender is writing a logging event (<see cref="T:log4net.Appender.FileAppender.MinimalLock" />)
	/// or synchronize by using a named system wide Mutex (<see cref="T:log4net.Appender.FileAppender.InterProcessLock" />).
	/// </para>
	/// <para>
	/// All locking strategies have issues and you should seriously consider using a different strategy that
	/// avoids having multiple processes logging to the same file.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	/// <author>Rodrigo B. de Oliveira</author>
	/// <author>Douglas de la Torre</author>
	/// <author>Niall Daley</author>
	// Token: 0x02000022 RID: 34
	public class FileAppender : TextWriterAppender
	{
		/// <summary>
		/// Default constructor
		/// </summary>
		/// <remarks>
		/// <para>
		/// Default constructor
		/// </para>
		/// </remarks>
		// Token: 0x06000137 RID: 311 RVA: 0x00004DF9 File Offset: 0x00002FF9
		public FileAppender()
		{
		}

		/// <summary>
		/// Construct a new appender using the layout, file and append mode.
		/// </summary>
		/// <param name="layout">the layout to use with this appender</param>
		/// <param name="filename">the full path to the file to write to</param>
		/// <param name="append">flag to indicate if the file should be appended to</param>
		/// <remarks>
		/// <para>
		/// Obsolete constructor.
		/// </para>
		/// </remarks>
		// Token: 0x06000138 RID: 312 RVA: 0x00004E20 File Offset: 0x00003020
		[Obsolete("Instead use the default constructor and set the Layout, File & AppendToFile properties")]
		public FileAppender(ILayout layout, string filename, bool append)
		{
			this.Layout = layout;
			this.File = filename;
			this.AppendToFile = append;
			this.ActivateOptions();
		}

		/// <summary>
		/// Construct a new appender using the layout and file specified.
		/// The file will be appended to.
		/// </summary>
		/// <param name="layout">the layout to use with this appender</param>
		/// <param name="filename">the full path to the file to write to</param>
		/// <remarks>
		/// <para>
		/// Obsolete constructor.
		/// </para>
		/// </remarks>
		// Token: 0x06000139 RID: 313 RVA: 0x00004E6C File Offset: 0x0000306C
		[Obsolete("Instead use the default constructor and set the Layout & File properties")]
		public FileAppender(ILayout layout, string filename)
			: this(layout, filename, true)
		{
		}

		/// <summary>
		/// Gets or sets the path to the file that logging will be written to.
		/// </summary>
		/// <value>
		/// The path to the file that logging will be written to.
		/// </value>
		/// <remarks>
		/// <para>
		/// If the path is relative it is taken as relative from 
		/// the application base directory.
		/// </para>
		/// </remarks>
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00004E77 File Offset: 0x00003077
		// (set) Token: 0x0600013B RID: 315 RVA: 0x00004E7F File Offset: 0x0000307F
		public virtual string File
		{
			get
			{
				return this.m_fileName;
			}
			set
			{
				this.m_fileName = value;
			}
		}

		/// <summary>
		/// Gets or sets a flag that indicates whether the file should be
		/// appended to or overwritten.
		/// </summary>
		/// <value>
		/// Indicates whether the file should be appended to or overwritten.
		/// </value>
		/// <remarks>
		/// <para>
		/// If the value is set to false then the file will be overwritten, if 
		/// it is set to true then the file will be appended to.
		/// </para>
		/// The default value is true.
		/// </remarks>
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00004E88 File Offset: 0x00003088
		// (set) Token: 0x0600013D RID: 317 RVA: 0x00004E90 File Offset: 0x00003090
		public bool AppendToFile
		{
			get
			{
				return this.m_appendToFile;
			}
			set
			{
				this.m_appendToFile = value;
			}
		}

		/// <summary>
		/// Gets or sets <see cref="P:log4net.Appender.FileAppender.Encoding" /> used to write to the file.
		/// </summary>
		/// <value>
		/// The <see cref="P:log4net.Appender.FileAppender.Encoding" /> used to write to the file.
		/// </value>
		/// <remarks>
		/// <para>
		/// The default encoding set is <see cref="P:System.Text.Encoding.Default" />
		/// which is the encoding for the system's current ANSI code page.
		/// </para>
		/// </remarks>
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00004E99 File Offset: 0x00003099
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00004EA1 File Offset: 0x000030A1
		public Encoding Encoding
		{
			get
			{
				return this.m_encoding;
			}
			set
			{
				this.m_encoding = value;
			}
		}

		/// <summary>
		/// Gets or sets the <see cref="P:log4net.Appender.FileAppender.SecurityContext" /> used to write to the file.
		/// </summary>
		/// <value>
		/// The <see cref="P:log4net.Appender.FileAppender.SecurityContext" /> used to write to the file.
		/// </value>
		/// <remarks>
		/// <para>
		/// Unless a <see cref="P:log4net.Appender.FileAppender.SecurityContext" /> specified here for this appender
		/// the <see cref="P:log4net.Core.SecurityContextProvider.DefaultProvider" /> is queried for the
		/// security context to use. The default behavior is to use the security context
		/// of the current thread.
		/// </para>
		/// </remarks>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00004EAA File Offset: 0x000030AA
		// (set) Token: 0x06000141 RID: 321 RVA: 0x00004EB2 File Offset: 0x000030B2
		public log4net.Core.SecurityContext SecurityContext
		{
			get
			{
				return this.m_securityContext;
			}
			set
			{
				this.m_securityContext = value;
			}
		}

		/// <summary>
		/// Gets or sets the <see cref="P:log4net.Appender.FileAppender.LockingModel" /> used to handle locking of the file.
		/// </summary>
		/// <value>
		/// The <see cref="P:log4net.Appender.FileAppender.LockingModel" /> used to lock the file.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets or sets the <see cref="P:log4net.Appender.FileAppender.LockingModel" /> used to handle locking of the file.
		/// </para>
		/// <para>
		/// There are three built in locking models, <see cref="T:log4net.Appender.FileAppender.ExclusiveLock" />, <see cref="T:log4net.Appender.FileAppender.MinimalLock" /> and <see cref="T:log4net.Appender.FileAppender.InterProcessLock" /> .
		/// The first locks the file from the start of logging to the end, the 
		/// second locks only for the minimal amount of time when logging each message
		/// and the last synchronizes processes using a named system wide Mutex.
		/// </para>
		/// <para>
		/// The default locking model is the <see cref="T:log4net.Appender.FileAppender.ExclusiveLock" />.
		/// </para>
		/// </remarks>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00004EBB File Offset: 0x000030BB
		// (set) Token: 0x06000143 RID: 323 RVA: 0x00004EC3 File Offset: 0x000030C3
		public FileAppender.LockingModelBase LockingModel
		{
			get
			{
				return this.m_lockingModel;
			}
			set
			{
				this.m_lockingModel = value;
			}
		}

		/// <summary>
		/// Activate the options on the file appender. 
		/// </summary>
		/// <remarks>
		/// <para>
		/// This is part of the <see cref="T:log4net.Core.IOptionHandler" /> delayed object
		/// activation scheme. The <see cref="M:log4net.Appender.FileAppender.ActivateOptions" /> method must 
		/// be called on this object after the configuration properties have
		/// been set. Until <see cref="M:log4net.Appender.FileAppender.ActivateOptions" /> is called this
		/// object is in an undefined state and must not be used. 
		/// </para>
		/// <para>
		/// If any of the configuration properties are modified then 
		/// <see cref="M:log4net.Appender.FileAppender.ActivateOptions" /> must be called again.
		/// </para>
		/// <para>
		/// This will cause the file to be opened.
		/// </para>
		/// </remarks>
		// Token: 0x06000144 RID: 324 RVA: 0x00004ECC File Offset: 0x000030CC
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			if (this.m_securityContext == null)
			{
				this.m_securityContext = SecurityContextProvider.DefaultProvider.CreateSecurityContext(this);
			}
			if (this.m_lockingModel == null)
			{
				this.m_lockingModel = new FileAppender.ExclusiveLock();
			}
			this.m_lockingModel.CurrentAppender = this;
			this.m_lockingModel.ActivateOptions();
			if (this.m_fileName != null)
			{
				using (this.SecurityContext.Impersonate(this))
				{
					this.m_fileName = FileAppender.ConvertToFullPath(this.m_fileName.Trim());
				}
				this.SafeOpenFile(this.m_fileName, this.m_appendToFile);
				return;
			}
			LogLog.Warn(FileAppender.declaringType, "FileAppender: File option not set for appender [" + base.Name + "].");
			LogLog.Warn(FileAppender.declaringType, "FileAppender: Are you using FileAppender instead of ConsoleAppender?");
		}

		/// <summary>
		/// Closes any previously opened file and calls the parent's <see cref="M:log4net.Appender.TextWriterAppender.Reset" />.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Resets the filename and the file stream.
		/// </para>
		/// </remarks>
		// Token: 0x06000145 RID: 325 RVA: 0x00004FAC File Offset: 0x000031AC
		protected override void Reset()
		{
			base.Reset();
			this.m_fileName = null;
		}

		/// <summary>
		/// Close this appender instance. The underlying stream or writer is also closed.
		/// </summary>
		// Token: 0x06000146 RID: 326 RVA: 0x00004FBB File Offset: 0x000031BB
		protected override void OnClose()
		{
			base.OnClose();
			this.m_lockingModel.OnClose();
		}

		/// <summary>
		/// Called to initialize the file writer
		/// </summary>
		/// <remarks>
		/// <para>
		/// Will be called for each logged message until the file is
		/// successfully opened.
		/// </para>
		/// </remarks>
		// Token: 0x06000147 RID: 327 RVA: 0x00004FCE File Offset: 0x000031CE
		protected override void PrepareWriter()
		{
			this.SafeOpenFile(this.m_fileName, this.m_appendToFile);
		}

		/// <summary>
		/// This method is called by the <see cref="M:AppenderSkeleton.DoAppend(LoggingEvent)" />
		/// method. 
		/// </summary>
		/// <param name="loggingEvent">The event to log.</param>
		/// <remarks>
		/// <para>
		/// Writes a log statement to the output stream if the output stream exists 
		/// and is writable.  
		/// </para>
		/// <para>
		/// The format of the output will depend on the appender's layout.
		/// </para>
		/// </remarks>
		// Token: 0x06000148 RID: 328 RVA: 0x00004FE4 File Offset: 0x000031E4
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (this.m_stream.AcquireLock())
			{
				try
				{
					base.Append(loggingEvent);
				}
				finally
				{
					this.m_stream.ReleaseLock();
				}
			}
		}

		/// <summary>
		/// This method is called by the <see cref="M:AppenderSkeleton.DoAppend(LoggingEvent[])" />
		/// method. 
		/// </summary>
		/// <param name="loggingEvents">The array of events to log.</param>
		/// <remarks>
		/// <para>
		/// Acquires the output file locks once before writing all the events to
		/// the stream.
		/// </para>
		/// </remarks>
		// Token: 0x06000149 RID: 329 RVA: 0x00005024 File Offset: 0x00003224
		protected override void Append(LoggingEvent[] loggingEvents)
		{
			if (this.m_stream.AcquireLock())
			{
				try
				{
					base.Append(loggingEvents);
				}
				finally
				{
					this.m_stream.ReleaseLock();
				}
			}
		}

		/// <summary>
		/// Writes a footer as produced by the embedded layout's <see cref="P:log4net.Layout.ILayout.Footer" /> property.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Writes a footer as produced by the embedded layout's <see cref="P:log4net.Layout.ILayout.Footer" /> property.
		/// </para>
		/// </remarks>
		// Token: 0x0600014A RID: 330 RVA: 0x00005064 File Offset: 0x00003264
		protected override void WriteFooter()
		{
			if (this.m_stream != null)
			{
				this.m_stream.AcquireLock();
				try
				{
					base.WriteFooter();
				}
				finally
				{
					this.m_stream.ReleaseLock();
				}
			}
		}

		/// <summary>
		/// Writes a header produced by the embedded layout's <see cref="P:log4net.Layout.ILayout.Header" /> property.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Writes a header produced by the embedded layout's <see cref="P:log4net.Layout.ILayout.Header" /> property.
		/// </para>
		/// </remarks>
		// Token: 0x0600014B RID: 331 RVA: 0x000050AC File Offset: 0x000032AC
		protected override void WriteHeader()
		{
			if (this.m_stream != null && this.m_stream.AcquireLock())
			{
				try
				{
					base.WriteHeader();
				}
				finally
				{
					this.m_stream.ReleaseLock();
				}
			}
		}

		/// <summary>
		/// Closes the underlying <see cref="T:System.IO.TextWriter" />.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Closes the underlying <see cref="T:System.IO.TextWriter" />.
		/// </para>
		/// </remarks>
		// Token: 0x0600014C RID: 332 RVA: 0x000050F4 File Offset: 0x000032F4
		protected override void CloseWriter()
		{
			if (this.m_stream != null)
			{
				this.m_stream.AcquireLock();
				try
				{
					base.CloseWriter();
				}
				finally
				{
					this.m_stream.ReleaseLock();
				}
			}
		}

		/// <summary>
		/// Closes the previously opened file.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Writes the <see cref="P:log4net.Layout.ILayout.Footer" /> to the file and then
		/// closes the file.
		/// </para>
		/// </remarks>
		// Token: 0x0600014D RID: 333 RVA: 0x0000513C File Offset: 0x0000333C
		protected void CloseFile()
		{
			this.WriteFooterAndCloseWriter();
		}

		/// <summary>
		/// Sets and <i>opens</i> the file where the log output will go. The specified file must be writable.
		/// </summary>
		/// <param name="fileName">The path to the log file. Must be a fully qualified path.</param>
		/// <param name="append">If true will append to fileName. Otherwise will truncate fileName</param>
		/// <remarks>
		/// <para>
		/// Calls <see cref="M:log4net.Appender.FileAppender.OpenFile(System.String,System.Boolean)" /> but guarantees not to throw an exception.
		/// Errors are passed to the <see cref="P:log4net.Appender.TextWriterAppender.ErrorHandler" />.
		/// </para>
		/// </remarks>
		// Token: 0x0600014E RID: 334 RVA: 0x00005144 File Offset: 0x00003344
		protected virtual void SafeOpenFile(string fileName, bool append)
		{
			try
			{
				this.OpenFile(fileName, append);
			}
			catch (Exception ex)
			{
				this.ErrorHandler.Error(string.Concat(new object[] { "OpenFile(", fileName, ",", append, ") call failed." }), ex, ErrorCode.FileOpenFailure);
			}
		}

		/// <summary>
		/// Sets and <i>opens</i> the file where the log output will go. The specified file must be writable.
		/// </summary>
		/// <param name="fileName">The path to the log file. Must be a fully qualified path.</param>
		/// <param name="append">If true will append to fileName. Otherwise will truncate fileName</param>
		/// <remarks>
		/// <para>
		/// If there was already an opened file, then the previous file
		/// is closed first.
		/// </para>
		/// <para>
		/// This method will ensure that the directory structure
		/// for the <paramref name="fileName" /> specified exists.
		/// </para>
		/// </remarks>
		// Token: 0x0600014F RID: 335 RVA: 0x000051B0 File Offset: 0x000033B0
		protected virtual void OpenFile(string fileName, bool append)
		{
			if (LogLog.IsErrorEnabled)
			{
				bool flag = false;
				using (this.SecurityContext.Impersonate(this))
				{
					flag = Path.IsPathRooted(fileName);
				}
				if (!flag)
				{
					LogLog.Error(FileAppender.declaringType, "INTERNAL ERROR. OpenFile(" + fileName + "): File name is not fully qualified.");
				}
			}
			lock (this)
			{
				this.Reset();
				LogLog.Debug(FileAppender.declaringType, string.Concat(new object[] { "Opening file for writing [", fileName, "] append [", append, "]" }));
				this.m_fileName = fileName;
				this.m_appendToFile = append;
				this.LockingModel.CurrentAppender = this;
				this.LockingModel.OpenFile(fileName, append, this.m_encoding);
				this.m_stream = new FileAppender.LockingStream(this.LockingModel);
				if (this.m_stream != null)
				{
					this.m_stream.AcquireLock();
					try
					{
						this.SetQWForFiles(this.m_stream);
					}
					finally
					{
						this.m_stream.ReleaseLock();
					}
				}
				this.WriteHeader();
			}
		}

		/// <summary>
		/// Sets the quiet writer used for file output
		/// </summary>
		/// <param name="fileStream">the file stream that has been opened for writing</param>
		/// <remarks>
		/// <para>
		/// This implementation of <see cref="M:SetQWForFiles(Stream)" /> creates a <see cref="T:System.IO.StreamWriter" />
		/// over the <paramref name="fileStream" /> and passes it to the 
		/// <see cref="M:SetQWForFiles(TextWriter)" /> method.
		/// </para>
		/// <para>
		/// This method can be overridden by sub classes that want to wrap the
		/// <see cref="T:System.IO.Stream" /> in some way, for example to encrypt the output
		/// data using a <c>System.Security.Cryptography.CryptoStream</c>.
		/// </para>
		/// </remarks>
		// Token: 0x06000150 RID: 336 RVA: 0x00005300 File Offset: 0x00003500
		protected virtual void SetQWForFiles(Stream fileStream)
		{
			this.SetQWForFiles(new StreamWriter(fileStream, this.m_encoding));
		}

		/// <summary>
		/// Sets the quiet writer being used.
		/// </summary>
		/// <param name="writer">the writer over the file stream that has been opened for writing</param>
		/// <remarks>
		/// <para>
		/// This method can be overridden by sub classes that want to
		/// wrap the <see cref="T:System.IO.TextWriter" /> in some way.
		/// </para>
		/// </remarks>
		// Token: 0x06000151 RID: 337 RVA: 0x00005314 File Offset: 0x00003514
		protected virtual void SetQWForFiles(TextWriter writer)
		{
			base.QuietWriter = new QuietTextWriter(writer, this.ErrorHandler);
		}

		/// <summary>
		/// Convert a path into a fully qualified path.
		/// </summary>
		/// <param name="path">The path to convert.</param>
		/// <returns>The fully qualified path.</returns>
		/// <remarks>
		/// <para>
		/// Converts the path specified to a fully
		/// qualified path. If the path is relative it is
		/// taken as relative from the application base 
		/// directory.
		/// </para>
		/// </remarks>
		// Token: 0x06000152 RID: 338 RVA: 0x00005328 File Offset: 0x00003528
		protected static string ConvertToFullPath(string path)
		{
			return SystemInfo.ConvertToFullPath(path);
		}

		/// <summary>
		/// Flag to indicate if we should append to the file
		/// or overwrite the file. The default is to append.
		/// </summary>
		// Token: 0x04000084 RID: 132
		private bool m_appendToFile = true;

		/// <summary>
		/// The name of the log file.
		/// </summary>
		// Token: 0x04000085 RID: 133
		private string m_fileName;

		/// <summary>
		/// The encoding to use for the file stream.
		/// </summary>
		// Token: 0x04000086 RID: 134
		private Encoding m_encoding = Encoding.GetEncoding(0);

		/// <summary>
		/// The security context to use for privileged calls
		/// </summary>
		// Token: 0x04000087 RID: 135
		private log4net.Core.SecurityContext m_securityContext;

		/// <summary>
		/// The stream to log to. Has added locking semantics
		/// </summary>
		// Token: 0x04000088 RID: 136
		private FileAppender.LockingStream m_stream;

		/// <summary>
		/// The locking model to use
		/// </summary>
		// Token: 0x04000089 RID: 137
		private FileAppender.LockingModelBase m_lockingModel = new FileAppender.ExclusiveLock();

		/// <summary>
		/// The fully qualified type of the FileAppender class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x0400008A RID: 138
		private static readonly Type declaringType = typeof(FileAppender);

		/// <summary>
		/// Write only <see cref="T:System.IO.Stream" /> that uses the <see cref="T:log4net.Appender.FileAppender.LockingModelBase" /> 
		/// to manage access to an underlying resource.
		/// </summary>
		// Token: 0x02000023 RID: 35
		private sealed class LockingStream : Stream, IDisposable
		{
			// Token: 0x06000154 RID: 340 RVA: 0x00005341 File Offset: 0x00003541
			public LockingStream(FileAppender.LockingModelBase locking)
			{
				if (locking == null)
				{
					throw new ArgumentException("Locking model may not be null", "locking");
				}
				this.m_lockingModel = locking;
			}

			// Token: 0x06000155 RID: 341 RVA: 0x0000536C File Offset: 0x0000356C
			public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				this.AssertLocked();
				IAsyncResult asyncResult = this.m_realStream.BeginRead(buffer, offset, count, callback, state);
				this.m_readTotal = this.EndRead(asyncResult);
				return asyncResult;
			}

			/// <summary>
			/// True asynchronous writes are not supported, the implementation forces a synchronous write.
			/// </summary>
			// Token: 0x06000156 RID: 342 RVA: 0x000053A0 File Offset: 0x000035A0
			public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				this.AssertLocked();
				IAsyncResult asyncResult = this.m_realStream.BeginWrite(buffer, offset, count, callback, state);
				this.EndWrite(asyncResult);
				return asyncResult;
			}

			// Token: 0x06000157 RID: 343 RVA: 0x000053CE File Offset: 0x000035CE
			public override void Close()
			{
				this.m_lockingModel.CloseFile();
			}

			// Token: 0x06000158 RID: 344 RVA: 0x000053DB File Offset: 0x000035DB
			public override int EndRead(IAsyncResult asyncResult)
			{
				this.AssertLocked();
				return this.m_readTotal;
			}

			// Token: 0x06000159 RID: 345 RVA: 0x000053E9 File Offset: 0x000035E9
			public override void EndWrite(IAsyncResult asyncResult)
			{
			}

			// Token: 0x0600015A RID: 346 RVA: 0x000053EB File Offset: 0x000035EB
			public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
			{
				this.AssertLocked();
				return this.m_realStream.ReadAsync(buffer, offset, count, cancellationToken);
			}

			// Token: 0x0600015B RID: 347 RVA: 0x00005403 File Offset: 0x00003603
			public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
			{
				this.AssertLocked();
				return base.WriteAsync(buffer, offset, count, cancellationToken);
			}

			// Token: 0x0600015C RID: 348 RVA: 0x00005416 File Offset: 0x00003616
			public override void Flush()
			{
				this.AssertLocked();
				this.m_realStream.Flush();
			}

			// Token: 0x0600015D RID: 349 RVA: 0x00005429 File Offset: 0x00003629
			public override int Read(byte[] buffer, int offset, int count)
			{
				return this.m_realStream.Read(buffer, offset, count);
			}

			// Token: 0x0600015E RID: 350 RVA: 0x00005439 File Offset: 0x00003639
			public override int ReadByte()
			{
				return this.m_realStream.ReadByte();
			}

			// Token: 0x0600015F RID: 351 RVA: 0x00005446 File Offset: 0x00003646
			public override long Seek(long offset, SeekOrigin origin)
			{
				this.AssertLocked();
				return this.m_realStream.Seek(offset, origin);
			}

			// Token: 0x06000160 RID: 352 RVA: 0x0000545B File Offset: 0x0000365B
			public override void SetLength(long value)
			{
				this.AssertLocked();
				this.m_realStream.SetLength(value);
			}

			// Token: 0x06000161 RID: 353 RVA: 0x0000546F File Offset: 0x0000366F
			void IDisposable.Dispose()
			{
				this.Close();
			}

			// Token: 0x06000162 RID: 354 RVA: 0x00005477 File Offset: 0x00003677
			public override void Write(byte[] buffer, int offset, int count)
			{
				this.AssertLocked();
				this.m_realStream.Write(buffer, offset, count);
			}

			// Token: 0x06000163 RID: 355 RVA: 0x0000548D File Offset: 0x0000368D
			public override void WriteByte(byte value)
			{
				this.AssertLocked();
				this.m_realStream.WriteByte(value);
			}

			// Token: 0x17000057 RID: 87
			// (get) Token: 0x06000164 RID: 356 RVA: 0x000054A1 File Offset: 0x000036A1
			public override bool CanRead
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000058 RID: 88
			// (get) Token: 0x06000165 RID: 357 RVA: 0x000054A4 File Offset: 0x000036A4
			public override bool CanSeek
			{
				get
				{
					this.AssertLocked();
					return this.m_realStream.CanSeek;
				}
			}

			// Token: 0x17000059 RID: 89
			// (get) Token: 0x06000166 RID: 358 RVA: 0x000054B7 File Offset: 0x000036B7
			public override bool CanWrite
			{
				get
				{
					this.AssertLocked();
					return this.m_realStream.CanWrite;
				}
			}

			// Token: 0x1700005A RID: 90
			// (get) Token: 0x06000167 RID: 359 RVA: 0x000054CA File Offset: 0x000036CA
			public override long Length
			{
				get
				{
					this.AssertLocked();
					return this.m_realStream.Length;
				}
			}

			// Token: 0x1700005B RID: 91
			// (get) Token: 0x06000168 RID: 360 RVA: 0x000054DD File Offset: 0x000036DD
			// (set) Token: 0x06000169 RID: 361 RVA: 0x000054F0 File Offset: 0x000036F0
			public override long Position
			{
				get
				{
					this.AssertLocked();
					return this.m_realStream.Position;
				}
				set
				{
					this.AssertLocked();
					this.m_realStream.Position = value;
				}
			}

			// Token: 0x0600016A RID: 362 RVA: 0x00005504 File Offset: 0x00003704
			private void AssertLocked()
			{
				if (this.m_realStream == null)
				{
					throw new FileAppender.LockingStream.LockStateException("The file is not currently locked");
				}
			}

			// Token: 0x0600016B RID: 363 RVA: 0x0000551C File Offset: 0x0000371C
			public bool AcquireLock()
			{
				bool flag = false;
				lock (this)
				{
					if (this.m_lockLevel == 0)
					{
						this.m_realStream = this.m_lockingModel.AcquireLock();
					}
					if (this.m_realStream != null)
					{
						this.m_lockLevel++;
						flag = true;
					}
				}
				return flag;
			}

			// Token: 0x0600016C RID: 364 RVA: 0x00005588 File Offset: 0x00003788
			public void ReleaseLock()
			{
				lock (this)
				{
					this.m_lockLevel--;
					if (this.m_lockLevel == 0)
					{
						this.m_lockingModel.ReleaseLock();
						this.m_realStream = null;
					}
				}
			}

			// Token: 0x0400008B RID: 139
			private Stream m_realStream;

			// Token: 0x0400008C RID: 140
			private FileAppender.LockingModelBase m_lockingModel;

			// Token: 0x0400008D RID: 141
			private int m_lockLevel;

			// Token: 0x0400008E RID: 142
			private int m_readTotal = -1;

			// Token: 0x02000025 RID: 37
			public sealed class LockStateException : LogException
			{
				// Token: 0x06000171 RID: 369 RVA: 0x0000560D File Offset: 0x0000380D
				public LockStateException(string message)
					: base(message)
				{
				}
			}
		}

		/// <summary>
		/// Locking model base class
		/// </summary>
		/// <remarks>
		/// <para>
		/// Base class for the locking models available to the <see cref="T:log4net.Appender.FileAppender" /> derived loggers.
		/// </para>
		/// </remarks>
		// Token: 0x02000026 RID: 38
		public abstract class LockingModelBase
		{
			/// <summary>
			/// Open the output file
			/// </summary>
			/// <param name="filename">The filename to use</param>
			/// <param name="append">Whether to append to the file, or overwrite</param>
			/// <param name="encoding">The encoding to use</param>
			/// <remarks>
			/// <para>
			/// Open the file specified and prepare for logging. 
			/// No writes will be made until <see cref="M:log4net.Appender.FileAppender.LockingModelBase.AcquireLock" /> is called.
			/// Must be called before any calls to <see cref="M:log4net.Appender.FileAppender.LockingModelBase.AcquireLock" />,
			/// <see cref="M:log4net.Appender.FileAppender.LockingModelBase.ReleaseLock" /> and <see cref="M:log4net.Appender.FileAppender.LockingModelBase.CloseFile" />.
			/// </para>
			/// </remarks>
			// Token: 0x06000172 RID: 370
			public abstract void OpenFile(string filename, bool append, Encoding encoding);

			/// <summary>
			/// Close the file
			/// </summary>
			/// <remarks>
			/// <para>
			/// Close the file. No further writes will be made.
			/// </para>
			/// </remarks>
			// Token: 0x06000173 RID: 371
			public abstract void CloseFile();

			/// <summary>
			/// Initializes all resources used by this locking model.
			/// </summary>
			// Token: 0x06000174 RID: 372
			public abstract void ActivateOptions();

			/// <summary>
			/// Disposes all resources that were initialized by this locking model.
			/// </summary>
			// Token: 0x06000175 RID: 373
			public abstract void OnClose();

			/// <summary>
			/// Acquire the lock on the file
			/// </summary>
			/// <returns>A stream that is ready to be written to.</returns>
			/// <remarks>
			/// <para>
			/// Acquire the lock on the file in preparation for writing to it. 
			/// Return a stream pointing to the file. <see cref="M:log4net.Appender.FileAppender.LockingModelBase.ReleaseLock" />
			/// must be called to release the lock on the output file.
			/// </para>
			/// </remarks>
			// Token: 0x06000176 RID: 374
			public abstract Stream AcquireLock();

			/// <summary>
			/// Release the lock on the file
			/// </summary>
			/// <remarks>
			/// <para>
			/// Release the lock on the file. No further writes will be made to the 
			/// stream until <see cref="M:log4net.Appender.FileAppender.LockingModelBase.AcquireLock" /> is called again.
			/// </para>
			/// </remarks>
			// Token: 0x06000177 RID: 375
			public abstract void ReleaseLock();

			/// <summary>
			/// Gets or sets the <see cref="T:log4net.Appender.FileAppender" /> for this LockingModel
			/// </summary>
			/// <value>
			/// The <see cref="T:log4net.Appender.FileAppender" /> for this LockingModel
			/// </value>
			/// <remarks>
			/// <para>
			/// The file appender this locking model is attached to and working on
			/// behalf of.
			/// </para>
			/// <para>
			/// The file appender is used to locate the security context and the error handler to use.
			/// </para>
			/// <para>
			/// The value of this property will be set before <see cref="M:log4net.Appender.FileAppender.LockingModelBase.OpenFile(System.String,System.Boolean,System.Text.Encoding)" /> is
			/// called.
			/// </para>
			/// </remarks>
			// Token: 0x1700005C RID: 92
			// (get) Token: 0x06000178 RID: 376 RVA: 0x00005616 File Offset: 0x00003816
			// (set) Token: 0x06000179 RID: 377 RVA: 0x0000561E File Offset: 0x0000381E
			public FileAppender CurrentAppender
			{
				get
				{
					return this.m_appender;
				}
				set
				{
					this.m_appender = value;
				}
			}

			/// <summary>
			/// Helper method that creates a FileStream under CurrentAppender's SecurityContext.
			/// </summary>
			/// <remarks>
			/// <para>
			/// Typically called during OpenFile or AcquireLock. 
			/// </para>
			/// <para>
			/// If the directory portion of the <paramref name="filename" /> does not exist, it is created
			/// via Directory.CreateDirecctory.
			/// </para>
			/// </remarks>
			/// <param name="filename"></param>
			/// <param name="append"></param>
			/// <param name="fileShare"></param>
			/// <returns></returns>
			// Token: 0x0600017A RID: 378 RVA: 0x00005628 File Offset: 0x00003828
			protected Stream CreateStream(string filename, bool append, FileShare fileShare)
			{
				Stream stream;
				using (this.CurrentAppender.SecurityContext.Impersonate(this))
				{
					string directoryName = Path.GetDirectoryName(filename);
					if (!Directory.Exists(directoryName))
					{
						Directory.CreateDirectory(directoryName);
					}
					FileMode fileMode = (append ? FileMode.Append : FileMode.Create);
					stream = new FileStream(filename, fileMode, FileAccess.Write, fileShare);
				}
				return stream;
			}

			/// <summary>
			/// Helper method to close <paramref name="stream" /> under CurrentAppender's SecurityContext.
			/// </summary>
			/// <remarks>
			/// Does not set <paramref name="stream" /> to null.
			/// </remarks>
			/// <param name="stream"></param>
			// Token: 0x0600017B RID: 379 RVA: 0x0000568C File Offset: 0x0000388C
			protected void CloseStream(Stream stream)
			{
				using (this.CurrentAppender.SecurityContext.Impersonate(this))
				{
					stream.Close();
				}
			}

			// Token: 0x0400008F RID: 143
			private FileAppender m_appender;
		}

		/// <summary>
		/// Hold an exclusive lock on the output file
		/// </summary>
		/// <remarks>
		/// <para>
		/// Open the file once for writing and hold it open until <see cref="M:log4net.Appender.FileAppender.ExclusiveLock.CloseFile" /> is called. 
		/// Maintains an exclusive lock on the file during this time.
		/// </para>
		/// </remarks>
		// Token: 0x02000027 RID: 39
		public class ExclusiveLock : FileAppender.LockingModelBase
		{
			/// <summary>
			/// Open the file specified and prepare for logging.
			/// </summary>
			/// <param name="filename">The filename to use</param>
			/// <param name="append">Whether to append to the file, or overwrite</param>
			/// <param name="encoding">The encoding to use</param>
			/// <remarks>
			/// <para>
			/// Open the file specified and prepare for logging. 
			/// No writes will be made until <see cref="M:log4net.Appender.FileAppender.ExclusiveLock.AcquireLock" /> is called.
			/// Must be called before any calls to <see cref="M:log4net.Appender.FileAppender.ExclusiveLock.AcquireLock" />,
			/// <see cref="M:log4net.Appender.FileAppender.ExclusiveLock.ReleaseLock" /> and <see cref="M:log4net.Appender.FileAppender.ExclusiveLock.CloseFile" />.
			/// </para>
			/// </remarks>
			// Token: 0x0600017D RID: 381 RVA: 0x000056D8 File Offset: 0x000038D8
			public override void OpenFile(string filename, bool append, Encoding encoding)
			{
				try
				{
					this.m_stream = base.CreateStream(filename, append, FileShare.Read);
				}
				catch (Exception ex)
				{
					base.CurrentAppender.ErrorHandler.Error("Unable to acquire lock on file " + filename + ". " + ex.Message);
				}
			}

			/// <summary>
			/// Close the file
			/// </summary>
			/// <remarks>
			/// <para>
			/// Close the file. No further writes will be made.
			/// </para>
			/// </remarks>
			// Token: 0x0600017E RID: 382 RVA: 0x00005730 File Offset: 0x00003930
			public override void CloseFile()
			{
				base.CloseStream(this.m_stream);
				this.m_stream = null;
			}

			/// <summary>
			/// Acquire the lock on the file
			/// </summary>
			/// <returns>A stream that is ready to be written to.</returns>
			/// <remarks>
			/// <para>
			/// Does nothing. The lock is already taken
			/// </para>
			/// </remarks>
			// Token: 0x0600017F RID: 383 RVA: 0x00005745 File Offset: 0x00003945
			public override Stream AcquireLock()
			{
				return this.m_stream;
			}

			/// <summary>
			/// Release the lock on the file
			/// </summary>
			/// <remarks>
			/// <para>
			/// Does nothing. The lock will be released when the file is closed.
			/// </para>
			/// </remarks>
			// Token: 0x06000180 RID: 384 RVA: 0x0000574D File Offset: 0x0000394D
			public override void ReleaseLock()
			{
			}

			/// <summary>
			/// Initializes all resources used by this locking model.
			/// </summary>
			// Token: 0x06000181 RID: 385 RVA: 0x0000574F File Offset: 0x0000394F
			public override void ActivateOptions()
			{
			}

			/// <summary>
			/// Disposes all resources that were initialized by this locking model.
			/// </summary>
			// Token: 0x06000182 RID: 386 RVA: 0x00005751 File Offset: 0x00003951
			public override void OnClose()
			{
			}

			// Token: 0x04000090 RID: 144
			private Stream m_stream;
		}

		/// <summary>
		/// Acquires the file lock for each write
		/// </summary>
		/// <remarks>
		/// <para>
		/// Opens the file once for each <see cref="M:log4net.Appender.FileAppender.MinimalLock.AcquireLock" />/<see cref="M:log4net.Appender.FileAppender.MinimalLock.ReleaseLock" /> cycle, 
		/// thus holding the lock for the minimal amount of time. This method of locking
		/// is considerably slower than <see cref="T:log4net.Appender.FileAppender.ExclusiveLock" /> but allows 
		/// other processes to move/delete the log file whilst logging continues.
		/// </para>
		/// </remarks>
		// Token: 0x02000028 RID: 40
		public class MinimalLock : FileAppender.LockingModelBase
		{
			/// <summary>
			/// Prepares to open the file when the first message is logged.
			/// </summary>
			/// <param name="filename">The filename to use</param>
			/// <param name="append">Whether to append to the file, or overwrite</param>
			/// <param name="encoding">The encoding to use</param>
			/// <remarks>
			/// <para>
			/// Open the file specified and prepare for logging. 
			/// No writes will be made until <see cref="M:log4net.Appender.FileAppender.MinimalLock.AcquireLock" /> is called.
			/// Must be called before any calls to <see cref="M:log4net.Appender.FileAppender.MinimalLock.AcquireLock" />,
			/// <see cref="M:log4net.Appender.FileAppender.MinimalLock.ReleaseLock" /> and <see cref="M:log4net.Appender.FileAppender.MinimalLock.CloseFile" />.
			/// </para>
			/// </remarks>
			// Token: 0x06000184 RID: 388 RVA: 0x0000575B File Offset: 0x0000395B
			public override void OpenFile(string filename, bool append, Encoding encoding)
			{
				this.m_filename = filename;
				this.m_append = append;
			}

			/// <summary>
			/// Close the file
			/// </summary>
			/// <remarks>
			/// <para>
			/// Close the file. No further writes will be made.
			/// </para>
			/// </remarks>
			// Token: 0x06000185 RID: 389 RVA: 0x0000576B File Offset: 0x0000396B
			public override void CloseFile()
			{
			}

			/// <summary>
			/// Acquire the lock on the file
			/// </summary>
			/// <returns>A stream that is ready to be written to.</returns>
			/// <remarks>
			/// <para>
			/// Acquire the lock on the file in preparation for writing to it. 
			/// Return a stream pointing to the file. <see cref="M:log4net.Appender.FileAppender.MinimalLock.ReleaseLock" />
			/// must be called to release the lock on the output file.
			/// </para>
			/// </remarks>
			// Token: 0x06000186 RID: 390 RVA: 0x00005770 File Offset: 0x00003970
			public override Stream AcquireLock()
			{
				if (this.m_stream == null)
				{
					try
					{
						this.m_stream = base.CreateStream(this.m_filename, this.m_append, FileShare.Read);
						this.m_append = true;
					}
					catch (Exception ex)
					{
						base.CurrentAppender.ErrorHandler.Error("Unable to acquire lock on file " + this.m_filename + ". " + ex.Message);
					}
				}
				return this.m_stream;
			}

			/// <summary>
			/// Release the lock on the file
			/// </summary>
			/// <remarks>
			/// <para>
			/// Release the lock on the file. No further writes will be made to the 
			/// stream until <see cref="M:log4net.Appender.FileAppender.MinimalLock.AcquireLock" /> is called again.
			/// </para>
			/// </remarks>
			// Token: 0x06000187 RID: 391 RVA: 0x000057EC File Offset: 0x000039EC
			public override void ReleaseLock()
			{
				base.CloseStream(this.m_stream);
				this.m_stream = null;
			}

			/// <summary>
			/// Initializes all resources used by this locking model.
			/// </summary>
			// Token: 0x06000188 RID: 392 RVA: 0x00005801 File Offset: 0x00003A01
			public override void ActivateOptions()
			{
			}

			/// <summary>
			/// Disposes all resources that were initialized by this locking model.
			/// </summary>
			// Token: 0x06000189 RID: 393 RVA: 0x00005803 File Offset: 0x00003A03
			public override void OnClose()
			{
			}

			// Token: 0x04000091 RID: 145
			private string m_filename;

			// Token: 0x04000092 RID: 146
			private bool m_append;

			// Token: 0x04000093 RID: 147
			private Stream m_stream;
		}

		/// <summary>
		/// Provides cross-process file locking.
		/// </summary>
		/// <author>Ron Grabowski</author>
		/// <author>Steve Wranovsky</author>
		// Token: 0x02000029 RID: 41
		public class InterProcessLock : FileAppender.LockingModelBase
		{
			/// <summary>
			/// Open the file specified and prepare for logging.
			/// </summary>
			/// <param name="filename">The filename to use</param>
			/// <param name="append">Whether to append to the file, or overwrite</param>
			/// <param name="encoding">The encoding to use</param>
			/// <remarks>
			/// <para>
			/// Open the file specified and prepare for logging. 
			/// No writes will be made until <see cref="M:log4net.Appender.FileAppender.InterProcessLock.AcquireLock" /> is called.
			/// Must be called before any calls to <see cref="M:log4net.Appender.FileAppender.InterProcessLock.AcquireLock" />,
			/// -<see cref="M:log4net.Appender.FileAppender.InterProcessLock.ReleaseLock" /> and <see cref="M:log4net.Appender.FileAppender.InterProcessLock.CloseFile" />.
			/// </para>
			/// </remarks>
			// Token: 0x0600018B RID: 395 RVA: 0x00005810 File Offset: 0x00003A10
			[SecuritySafeCritical]
			public override void OpenFile(string filename, bool append, Encoding encoding)
			{
				try
				{
					this.m_stream = base.CreateStream(filename, append, FileShare.ReadWrite);
				}
				catch (Exception ex)
				{
					base.CurrentAppender.ErrorHandler.Error("Unable to acquire lock on file " + filename + ". " + ex.Message);
				}
			}

			/// <summary>
			/// Close the file
			/// </summary>
			/// <remarks>
			/// <para>
			/// Close the file. No further writes will be made.
			/// </para>
			/// </remarks>
			// Token: 0x0600018C RID: 396 RVA: 0x00005868 File Offset: 0x00003A68
			public override void CloseFile()
			{
				try
				{
					base.CloseStream(this.m_stream);
					this.m_stream = null;
				}
				finally
				{
					this.ReleaseLock();
				}
			}

			/// <summary>
			/// Acquire the lock on the file
			/// </summary>
			/// <returns>A stream that is ready to be written to.</returns>
			/// <remarks>
			/// <para>
			/// Does nothing. The lock is already taken
			/// </para>
			/// </remarks>
			// Token: 0x0600018D RID: 397 RVA: 0x000058A4 File Offset: 0x00003AA4
			public override Stream AcquireLock()
			{
				if (this.m_mutex != null)
				{
					this.m_mutex.WaitOne();
					this.m_recursiveWatch++;
					if (this.m_stream != null && this.m_stream.CanSeek)
					{
						this.m_stream.Seek(0L, SeekOrigin.End);
					}
				}
				else
				{
					base.CurrentAppender.ErrorHandler.Error("Programming error, no mutex available to acquire lock! From here on things will be dangerous!");
				}
				return this.m_stream;
			}

			/// <summary>
			/// Releases the lock and allows others to acquire a lock.
			/// </summary>
			// Token: 0x0600018E RID: 398 RVA: 0x00005914 File Offset: 0x00003B14
			public override void ReleaseLock()
			{
				if (this.m_mutex != null)
				{
					if (this.m_recursiveWatch > 0)
					{
						this.m_recursiveWatch--;
						this.m_mutex.ReleaseMutex();
						return;
					}
				}
				else
				{
					base.CurrentAppender.ErrorHandler.Error("Programming error, no mutex available to release the lock!");
				}
			}

			/// <summary>
			/// Initializes all resources used by this locking model.
			/// </summary>
			// Token: 0x0600018F RID: 399 RVA: 0x00005964 File Offset: 0x00003B64
			public override void ActivateOptions()
			{
				if (this.m_mutex == null)
				{
					string text = base.CurrentAppender.File.Replace("\\", "_").Replace(":", "_").Replace("/", "_");
					this.m_mutex = new Mutex(false, text);
					return;
				}
				base.CurrentAppender.ErrorHandler.Error("Programming error, mutex already initialized!");
			}

			/// <summary>
			/// Disposes all resources that were initialized by this locking model.
			/// </summary>
			// Token: 0x06000190 RID: 400 RVA: 0x000059D5 File Offset: 0x00003BD5
			public override void OnClose()
			{
				if (this.m_mutex != null)
				{
					this.m_mutex.Dispose();
					this.m_mutex = null;
					return;
				}
				base.CurrentAppender.ErrorHandler.Error("Programming error, mutex not initialized!");
			}

			// Token: 0x04000094 RID: 148
			private Mutex m_mutex;

			// Token: 0x04000095 RID: 149
			private Stream m_stream;

			// Token: 0x04000096 RID: 150
			private int m_recursiveWatch;
		}
	}
}
