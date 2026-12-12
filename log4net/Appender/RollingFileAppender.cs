using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Threading;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	/// <summary>
	/// Appender that rolls log files based on size or date or both.
	/// </summary>
	/// <remarks>
	/// <para>
	/// RollingFileAppender can roll log files based on size or date or both
	/// depending on the setting of the <see cref="P:log4net.Appender.RollingFileAppender.RollingStyle" /> property.
	/// When set to <see cref="F:log4net.Appender.RollingFileAppender.RollingMode.Size" /> the log file will be rolled
	/// once its size exceeds the <see cref="P:log4net.Appender.RollingFileAppender.MaximumFileSize" />.
	/// When set to <see cref="F:log4net.Appender.RollingFileAppender.RollingMode.Date" /> the log file will be rolled
	/// once the date boundary specified in the <see cref="P:log4net.Appender.RollingFileAppender.DatePattern" /> property
	/// is crossed.
	/// When set to <see cref="F:log4net.Appender.RollingFileAppender.RollingMode.Composite" /> the log file will be
	/// rolled once the date boundary specified in the <see cref="P:log4net.Appender.RollingFileAppender.DatePattern" /> property
	/// is crossed, but within a date boundary the file will also be rolled
	/// once its size exceeds the <see cref="P:log4net.Appender.RollingFileAppender.MaximumFileSize" />.
	/// When set to <see cref="F:log4net.Appender.RollingFileAppender.RollingMode.Once" /> the log file will be rolled when
	/// the appender is configured. This effectively means that the log file can be
	/// rolled once per program execution.
	/// </para>
	/// <para>
	/// A of few additional optional features have been added:
	/// <list type="bullet">
	/// <item>Attach date pattern for current log file <see cref="P:log4net.Appender.RollingFileAppender.StaticLogFileName" /></item>
	/// <item>Backup number increments for newer files <see cref="P:log4net.Appender.RollingFileAppender.CountDirection" /></item>
	/// <item>Infinite number of backups by file size <see cref="P:log4net.Appender.RollingFileAppender.MaxSizeRollBackups" /></item>
	/// </list>
	/// </para>
	///
	/// <note>
	/// <para>
	/// For large or infinite numbers of backup files a <see cref="P:log4net.Appender.RollingFileAppender.CountDirection" /> 
	/// greater than zero is highly recommended, otherwise all the backup files need
	/// to be renamed each time a new backup is created.
	/// </para>
	/// <para>
	/// When Date/Time based rolling is used setting <see cref="P:log4net.Appender.RollingFileAppender.StaticLogFileName" /> 
	/// to <see langword="true" /> will reduce the number of file renamings to few or none.
	/// </para>
	/// </note>
	///
	/// <note type="caution">
	/// <para>
	/// Changing <see cref="P:log4net.Appender.RollingFileAppender.StaticLogFileName" /> or <see cref="P:log4net.Appender.RollingFileAppender.CountDirection" /> without clearing
	/// the log file directory of backup files will cause unexpected and unwanted side effects.  
	/// </para>
	/// </note>
	///
	/// <para>
	/// If Date/Time based rolling is enabled this appender will attempt to roll existing files
	/// in the directory without a Date/Time tag based on the last write date of the base log file.
	/// The appender only rolls the log file when a message is logged. If Date/Time based rolling 
	/// is enabled then the appender will not roll the log file at the Date/Time boundary but
	/// at the point when the next message is logged after the boundary has been crossed.
	/// </para>
	///
	/// <para>
	/// The <see cref="T:log4net.Appender.RollingFileAppender" /> extends the <see cref="T:log4net.Appender.FileAppender" /> and
	/// has the same behavior when opening the log file.
	/// The appender will first try to open the file for writing when <see cref="M:log4net.Appender.RollingFileAppender.ActivateOptions" />
	/// is called. This will typically be during configuration.
	/// If the file cannot be opened for writing the appender will attempt
	/// to open the file again each time a message is logged to the appender.
	/// If the file cannot be opened for writing when a message is logged then
	/// the message will be discarded by this appender.
	/// </para>
	/// <para>
	/// When rolling a backup file necessitates deleting an older backup file the
	/// file to be deleted is moved to a temporary name before being deleted.
	/// </para>
	///
	/// <note type="caution">
	/// <para>
	/// A maximum number of backup files when rolling on date/time boundaries is not supported.
	/// </para>
	/// </note>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	/// <author>Aspi Havewala</author>
	/// <author>Douglas de la Torre</author>
	/// <author>Edward Smit</author>
	// Token: 0x0200003B RID: 59
	public class RollingFileAppender : FileAppender
	{
		/// <summary>
		/// Cleans up all resources used by this appender.
		/// </summary>
		// Token: 0x06000201 RID: 513 RVA: 0x00006BF4 File Offset: 0x00004DF4
		~RollingFileAppender()
		{
			if (this.m_mutexForRolling != null)
			{
				this.m_mutexForRolling.Dispose();
				this.m_mutexForRolling = null;
			}
		}

		/// <summary>
		/// Gets or sets the strategy for determining the current date and time. The default
		/// implementation is to use LocalDateTime which internally calls through to DateTime.Now. 
		/// DateTime.UtcNow may be used on frameworks newer than .NET 1.0 by specifying
		/// <see cref="T:log4net.Appender.RollingFileAppender.UniversalDateTime" />.
		/// </summary>
		/// <value>
		/// An implementation of the <see cref="T:log4net.Appender.RollingFileAppender.IDateTime" /> interface which returns the current date and time.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets or sets the <see cref="T:log4net.Appender.RollingFileAppender.IDateTime" /> used to return the current date and time.
		/// </para>
		/// <para>
		/// There are two built strategies for determining the current date and time, 
		/// <see cref="T:log4net.Appender.RollingFileAppender.LocalDateTime" />
		/// and <see cref="T:log4net.Appender.RollingFileAppender.UniversalDateTime" />.
		/// </para>
		/// <para>
		/// The default strategy is <see cref="T:log4net.Appender.RollingFileAppender.LocalDateTime" />.
		/// </para>
		/// </remarks>
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000202 RID: 514 RVA: 0x00006C34 File Offset: 0x00004E34
		// (set) Token: 0x06000203 RID: 515 RVA: 0x00006C3C File Offset: 0x00004E3C
		public RollingFileAppender.IDateTime DateTimeStrategy
		{
			get
			{
				return this.m_dateTime;
			}
			set
			{
				this.m_dateTime = value;
			}
		}

		/// <summary>
		/// Gets or sets the date pattern to be used for generating file names
		/// when rolling over on date.
		/// </summary>
		/// <value>
		/// The date pattern to be used for generating file names when rolling 
		/// over on date.
		/// </value>
		/// <remarks>
		/// <para>
		/// Takes a string in the same format as expected by 
		/// <see cref="T:log4net.DateFormatter.SimpleDateFormatter" />.
		/// </para>
		/// <para>
		/// This property determines the rollover schedule when rolling over
		/// on date.
		/// </para>
		/// </remarks>
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000204 RID: 516 RVA: 0x00006C45 File Offset: 0x00004E45
		// (set) Token: 0x06000205 RID: 517 RVA: 0x00006C4D File Offset: 0x00004E4D
		public string DatePattern
		{
			get
			{
				return this.m_datePattern;
			}
			set
			{
				this.m_datePattern = value;
			}
		}

		/// <summary>
		/// Gets or sets the maximum number of backup files that are kept before
		/// the oldest is erased.
		/// </summary>
		/// <value>
		/// The maximum number of backup files that are kept before the oldest is
		/// erased.
		/// </value>
		/// <remarks>
		/// <para>
		/// If set to zero, then there will be no backup files and the log file 
		/// will be truncated when it reaches <see cref="P:log4net.Appender.RollingFileAppender.MaxFileSize" />.  
		/// </para>
		/// <para>
		/// If a negative number is supplied then no deletions will be made.  Note 
		/// that this could result in very slow performance as a large number of 
		/// files are rolled over unless <see cref="P:log4net.Appender.RollingFileAppender.CountDirection" /> is used.
		/// </para>
		/// <para>
		/// The maximum applies to <b>each</b> time based group of files and 
		/// <b>not</b> the total.
		/// </para>
		/// </remarks>
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000206 RID: 518 RVA: 0x00006C56 File Offset: 0x00004E56
		// (set) Token: 0x06000207 RID: 519 RVA: 0x00006C5E File Offset: 0x00004E5E
		public int MaxSizeRollBackups
		{
			get
			{
				return this.m_maxSizeRollBackups;
			}
			set
			{
				this.m_maxSizeRollBackups = value;
			}
		}

		/// <summary>
		/// Gets or sets the maximum size that the output file is allowed to reach
		/// before being rolled over to backup files.
		/// </summary>
		/// <value>
		/// The maximum size in bytes that the output file is allowed to reach before being 
		/// rolled over to backup files.
		/// </value>
		/// <remarks>
		/// <para>
		/// This property is equivalent to <see cref="P:log4net.Appender.RollingFileAppender.MaximumFileSize" /> except
		/// that it is required for differentiating the setter taking a
		/// <see cref="T:System.Int64" /> argument from the setter taking a <see cref="T:System.String" /> 
		/// argument.
		/// </para>
		/// <para>
		/// The default maximum file size is 10MB (10*1024*1024).
		/// </para>
		/// </remarks>
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000208 RID: 520 RVA: 0x00006C67 File Offset: 0x00004E67
		// (set) Token: 0x06000209 RID: 521 RVA: 0x00006C6F File Offset: 0x00004E6F
		public long MaxFileSize
		{
			get
			{
				return this.m_maxFileSize;
			}
			set
			{
				this.m_maxFileSize = value;
			}
		}

		/// <summary>
		/// Gets or sets the maximum size that the output file is allowed to reach
		/// before being rolled over to backup files.
		/// </summary>
		/// <value>
		/// The maximum size that the output file is allowed to reach before being 
		/// rolled over to backup files.
		/// </value>
		/// <remarks>
		/// <para>
		/// This property allows you to specify the maximum size with the
		/// suffixes "KB", "MB" or "GB" so that the size is interpreted being 
		/// expressed respectively in kilobytes, megabytes or gigabytes. 
		/// </para>
		/// <para>
		/// For example, the value "10KB" will be interpreted as 10240 bytes.
		/// </para>
		/// <para>
		/// The default maximum file size is 10MB.
		/// </para>
		/// <para>
		/// If you have the option to set the maximum file size programmatically
		/// consider using the <see cref="P:log4net.Appender.RollingFileAppender.MaxFileSize" /> property instead as this
		/// allows you to set the size in bytes as a <see cref="T:System.Int64" />.
		/// </para>
		/// </remarks>
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600020A RID: 522 RVA: 0x00006C78 File Offset: 0x00004E78
		// (set) Token: 0x0600020B RID: 523 RVA: 0x00006C8A File Offset: 0x00004E8A
		public string MaximumFileSize
		{
			get
			{
				return this.m_maxFileSize.ToString(NumberFormatInfo.InvariantInfo);
			}
			set
			{
				this.m_maxFileSize = OptionConverter.ToFileSize(value, this.m_maxFileSize + 1L);
			}
		}

		/// <summary>
		/// Gets or sets the rolling file count direction. 
		/// </summary>
		/// <value>
		/// The rolling file count direction.
		/// </value>
		/// <remarks>
		/// <para>
		/// Indicates if the current file is the lowest numbered file or the
		/// highest numbered file.
		/// </para>
		/// <para>
		/// By default newer files have lower numbers (<see cref="P:log4net.Appender.RollingFileAppender.CountDirection" /> &lt; 0),
		/// i.e. log.1 is most recent, log.5 is the 5th backup, etc...
		/// </para>
		/// <para>
		/// <see cref="P:log4net.Appender.RollingFileAppender.CountDirection" /> &gt;= 0 does the opposite i.e.
		/// log.1 is the first backup made, log.5 is the 5th backup made, etc.
		/// For infinite backups use <see cref="P:log4net.Appender.RollingFileAppender.CountDirection" /> &gt;= 0 to reduce 
		/// rollover costs.
		/// </para>
		/// <para>The default file count direction is -1.</para>
		/// </remarks>
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600020C RID: 524 RVA: 0x00006CA1 File Offset: 0x00004EA1
		// (set) Token: 0x0600020D RID: 525 RVA: 0x00006CA9 File Offset: 0x00004EA9
		public int CountDirection
		{
			get
			{
				return this.m_countDirection;
			}
			set
			{
				this.m_countDirection = value;
			}
		}

		/// <summary>
		/// Gets or sets the rolling style.
		/// </summary>
		/// <value>The rolling style.</value>
		/// <remarks>
		/// <para>
		/// The default rolling style is <see cref="F:log4net.Appender.RollingFileAppender.RollingMode.Composite" />.
		/// </para>
		/// <para>
		/// When set to <see cref="F:log4net.Appender.RollingFileAppender.RollingMode.Once" /> this appender's
		/// <see cref="P:log4net.Appender.FileAppender.AppendToFile" /> property is set to <c>false</c>, otherwise
		/// the appender would append to a single file rather than rolling
		/// the file each time it is opened.
		/// </para>
		/// </remarks>
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600020E RID: 526 RVA: 0x00006CB2 File Offset: 0x00004EB2
		// (set) Token: 0x0600020F RID: 527 RVA: 0x00006CBC File Offset: 0x00004EBC
		public RollingFileAppender.RollingMode RollingStyle
		{
			get
			{
				return this.m_rollingStyle;
			}
			set
			{
				this.m_rollingStyle = value;
				switch (this.m_rollingStyle)
				{
				case RollingFileAppender.RollingMode.Once:
					this.m_rollDate = false;
					this.m_rollSize = false;
					base.AppendToFile = false;
					return;
				case RollingFileAppender.RollingMode.Size:
					this.m_rollDate = false;
					this.m_rollSize = true;
					return;
				case RollingFileAppender.RollingMode.Date:
					this.m_rollDate = true;
					this.m_rollSize = false;
					return;
				case RollingFileAppender.RollingMode.Composite:
					this.m_rollDate = true;
					this.m_rollSize = true;
					return;
				default:
					return;
				}
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to preserve the file name extension when rolling.
		/// </summary>
		/// <value>
		/// <c>true</c> if the file name extension should be preserved.
		/// </value>
		/// <remarks>
		/// <para>
		/// By default file.log is rolled to file.log.yyyy-MM-dd or file.log.curSizeRollBackup.
		/// However, under Windows the new file name will loose any program associations as the
		/// extension is changed. Optionally file.log can be renamed to file.yyyy-MM-dd.log or
		/// file.curSizeRollBackup.log to maintain any program associations.
		/// </para>
		/// </remarks>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000210 RID: 528 RVA: 0x00006D30 File Offset: 0x00004F30
		// (set) Token: 0x06000211 RID: 529 RVA: 0x00006D38 File Offset: 0x00004F38
		public bool PreserveLogFileNameExtension
		{
			get
			{
				return this.m_preserveLogFileNameExtension;
			}
			set
			{
				this.m_preserveLogFileNameExtension = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to always log to
		/// the same file.
		/// </summary>
		/// <value>
		/// <c>true</c> if always should be logged to the same file, otherwise <c>false</c>.
		/// </value>
		/// <remarks>
		/// <para>
		/// By default file.log is always the current file.  Optionally
		/// file.log.yyyy-mm-dd for current formatted datePattern can by the currently
		/// logging file (or file.log.curSizeRollBackup or even
		/// file.log.yyyy-mm-dd.curSizeRollBackup).
		/// </para>
		/// <para>
		/// This will make time based rollovers with a large number of backups 
		/// much faster as the appender it won't have to rename all the backups!
		/// </para>
		/// </remarks>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000212 RID: 530 RVA: 0x00006D41 File Offset: 0x00004F41
		// (set) Token: 0x06000213 RID: 531 RVA: 0x00006D49 File Offset: 0x00004F49
		public bool StaticLogFileName
		{
			get
			{
				return this.m_staticLogFileName;
			}
			set
			{
				this.m_staticLogFileName = value;
			}
		}

		/// <summary>
		/// Sets the quiet writer being used.
		/// </summary>
		/// <remarks>
		/// This method can be overridden by sub classes.
		/// </remarks>
		/// <param name="writer">the writer to set</param>
		// Token: 0x06000214 RID: 532 RVA: 0x00006D52 File Offset: 0x00004F52
		protected override void SetQWForFiles(TextWriter writer)
		{
			base.QuietWriter = new CountingQuietTextWriter(writer, this.ErrorHandler);
		}

		/// <summary>
		/// Write out a logging event.
		/// </summary>
		/// <param name="loggingEvent">the event to write to file.</param>
		/// <remarks>
		/// <para>
		/// Handles append time behavior for RollingFileAppender.  This checks
		/// if a roll over either by date (checked first) or time (checked second)
		/// is need and then appends to the file last.
		/// </para>
		/// </remarks>
		// Token: 0x06000215 RID: 533 RVA: 0x00006D66 File Offset: 0x00004F66
		protected override void Append(LoggingEvent loggingEvent)
		{
			this.AdjustFileBeforeAppend();
			base.Append(loggingEvent);
		}

		/// <summary>
		/// Write out an array of logging events.
		/// </summary>
		/// <param name="loggingEvents">the events to write to file.</param>
		/// <remarks>
		/// <para>
		/// Handles append time behavior for RollingFileAppender.  This checks
		/// if a roll over either by date (checked first) or time (checked second)
		/// is need and then appends to the file last.
		/// </para>
		/// </remarks>
		// Token: 0x06000216 RID: 534 RVA: 0x00006D75 File Offset: 0x00004F75
		protected override void Append(LoggingEvent[] loggingEvents)
		{
			this.AdjustFileBeforeAppend();
			base.Append(loggingEvents);
		}

		/// <summary>
		/// Performs any required rolling before outputting the next event
		/// </summary>
		/// <remarks>
		/// <para>
		/// Handles append time behavior for RollingFileAppender.  This checks
		/// if a roll over either by date (checked first) or time (checked second)
		/// is need and then appends to the file last.
		/// </para>
		/// </remarks>
		// Token: 0x06000217 RID: 535 RVA: 0x00006D84 File Offset: 0x00004F84
		protected virtual void AdjustFileBeforeAppend()
		{
			try
			{
				if (this.m_mutexForRolling != null)
				{
					this.m_mutexForRolling.WaitOne();
				}
				if (this.m_rollDate)
				{
					DateTime now = this.m_dateTime.Now;
					if (now >= this.m_nextCheck)
					{
						this.m_now = now;
						this.m_nextCheck = this.NextCheckDate(this.m_now, this.m_rollPoint);
						this.RollOverTime(true);
					}
				}
				if (this.m_rollSize && this.File != null && ((CountingQuietTextWriter)base.QuietWriter).Count >= this.m_maxFileSize)
				{
					this.RollOverSize();
				}
			}
			finally
			{
				if (this.m_mutexForRolling != null)
				{
					this.m_mutexForRolling.ReleaseMutex();
				}
			}
		}

		/// <summary>
		/// Creates and opens the file for logging.  If <see cref="P:log4net.Appender.RollingFileAppender.StaticLogFileName" />
		/// is false then the fully qualified name is determined and used.
		/// </summary>
		/// <param name="fileName">the name of the file to open</param>
		/// <param name="append">true to append to existing file</param>
		/// <remarks>
		/// <para>This method will ensure that the directory structure
		/// for the <paramref name="fileName" /> specified exists.</para>
		/// </remarks>
		// Token: 0x06000218 RID: 536 RVA: 0x00006E44 File Offset: 0x00005044
		protected override void OpenFile(string fileName, bool append)
		{
			lock (this)
			{
				fileName = this.GetNextOutputFileName(fileName);
				long num = 0L;
				if (append)
				{
					using (base.SecurityContext.Impersonate(this))
					{
						if (global::System.IO.File.Exists(fileName))
						{
							num = new FileInfo(fileName).Length;
						}
						goto IL_007A;
					}
				}
				if (LogLog.IsErrorEnabled && this.m_maxSizeRollBackups != 0 && this.FileExists(fileName))
				{
					LogLog.Error(RollingFileAppender.declaringType, "RollingFileAppender: INTERNAL ERROR. Append is False but OutputFile [" + fileName + "] already exists.");
				}
				IL_007A:
				if (!this.m_staticLogFileName)
				{
					this.m_scheduledFilename = fileName;
				}
				base.OpenFile(fileName, append);
				((CountingQuietTextWriter)base.QuietWriter).Count = num;
			}
		}

		/// <summary>
		/// Get the current output file name
		/// </summary>
		/// <param name="fileName">the base file name</param>
		/// <returns>the output file name</returns>
		/// <remarks>
		/// The output file name is based on the base fileName specified.
		/// If <see cref="P:log4net.Appender.RollingFileAppender.StaticLogFileName" /> is set then the output 
		/// file name is the same as the base file passed in. Otherwise
		/// the output file depends on the date pattern, on the count
		/// direction or both.
		/// </remarks>
		// Token: 0x06000219 RID: 537 RVA: 0x00006F1C File Offset: 0x0000511C
		protected string GetNextOutputFileName(string fileName)
		{
			if (!this.m_staticLogFileName)
			{
				fileName = fileName.Trim();
				if (this.m_rollDate)
				{
					fileName = this.CombinePath(fileName, this.m_now.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo));
				}
				if (this.m_countDirection >= 0)
				{
					fileName = this.CombinePath(fileName, "." + this.m_curSizeRollBackups);
				}
			}
			return fileName;
		}

		/// <summary>
		/// Determines curSizeRollBackups (only within the current roll point)
		/// </summary>
		// Token: 0x0600021A RID: 538 RVA: 0x00006F88 File Offset: 0x00005188
		private void DetermineCurSizeRollBackups()
		{
			this.m_curSizeRollBackups = 0;
			string text = null;
			string text2 = null;
			using (base.SecurityContext.Impersonate(this))
			{
				text = Path.GetFullPath(this.m_baseFileName);
				text2 = Path.GetFileName(text);
			}
			ArrayList existingFiles = this.GetExistingFiles(text);
			this.InitializeRollBackups(text2, existingFiles);
			LogLog.Debug(RollingFileAppender.declaringType, "curSizeRollBackups starts at [" + this.m_curSizeRollBackups + "]");
		}

		/// <summary>
		/// Generates a wildcard pattern that can be used to find all files
		/// that are similar to the base file name.
		/// </summary>
		/// <param name="baseFileName"></param>
		/// <returns></returns>
		// Token: 0x0600021B RID: 539 RVA: 0x00007010 File Offset: 0x00005210
		private string GetWildcardPatternForFile(string baseFileName)
		{
			if (this.m_preserveLogFileNameExtension)
			{
				return Path.GetFileNameWithoutExtension(baseFileName) + "*" + Path.GetExtension(baseFileName);
			}
			return baseFileName + '*';
		}

		/// <summary>
		/// Builds a list of filenames for all files matching the base filename plus a file
		/// pattern.
		/// </summary>
		/// <param name="baseFilePath"></param>
		/// <returns></returns>
		// Token: 0x0600021C RID: 540 RVA: 0x00007040 File Offset: 0x00005240
		private ArrayList GetExistingFiles(string baseFilePath)
		{
			ArrayList arrayList = new ArrayList();
			string text = null;
			using (base.SecurityContext.Impersonate(this))
			{
				string fullPath = Path.GetFullPath(baseFilePath);
				text = Path.GetDirectoryName(fullPath);
				if (Directory.Exists(text))
				{
					string fileName = Path.GetFileName(fullPath);
					string[] files = Directory.GetFiles(text, this.GetWildcardPatternForFile(fileName));
					if (files != null)
					{
						for (int i = 0; i < files.Length; i++)
						{
							string fileName2 = Path.GetFileName(files[i]);
							if (fileName2.StartsWith(Path.GetFileNameWithoutExtension(fileName)))
							{
								arrayList.Add(fileName2);
							}
						}
					}
				}
			}
			LogLog.Debug(RollingFileAppender.declaringType, "Searched for existing files in [" + text + "]");
			return arrayList;
		}

		/// <summary>
		/// Initiates a roll over if needed for crossing a date boundary since the last run.
		/// </summary>
		// Token: 0x0600021D RID: 541 RVA: 0x00007104 File Offset: 0x00005304
		private void RollOverIfDateBoundaryCrossing()
		{
			if (this.m_staticLogFileName && this.m_rollDate && this.FileExists(this.m_baseFileName))
			{
				DateTime dateTime;
				using (base.SecurityContext.Impersonate(this))
				{
					if (this.DateTimeStrategy is RollingFileAppender.UniversalDateTime)
					{
						dateTime = global::System.IO.File.GetLastWriteTimeUtc(this.m_baseFileName);
					}
					else
					{
						dateTime = global::System.IO.File.GetLastWriteTime(this.m_baseFileName);
					}
				}
				LogLog.Debug(RollingFileAppender.declaringType, string.Concat(new string[]
				{
					"[",
					dateTime.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo),
					"] vs. [",
					this.m_now.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo),
					"]"
				}));
				if (!dateTime.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo).Equals(this.m_now.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo)))
				{
					this.m_scheduledFilename = this.CombinePath(this.m_baseFileName, dateTime.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo));
					LogLog.Debug(RollingFileAppender.declaringType, "Initial roll over to [" + this.m_scheduledFilename + "]");
					this.RollOverTime(false);
					LogLog.Debug(RollingFileAppender.declaringType, "curSizeRollBackups after rollOver at [" + this.m_curSizeRollBackups + "]");
				}
			}
		}

		/// <summary>
		/// Initializes based on existing conditions at time of <see cref="M:log4net.Appender.RollingFileAppender.ActivateOptions" />.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Initializes based on existing conditions at time of <see cref="M:log4net.Appender.RollingFileAppender.ActivateOptions" />.
		/// The following is done
		/// <list type="bullet">
		/// <item>determine curSizeRollBackups (only within the current roll point)</item>
		/// <item>initiates a roll over if needed for crossing a date boundary since the last run.</item>
		/// </list>
		/// </para>
		/// </remarks>
		// Token: 0x0600021E RID: 542 RVA: 0x00007284 File Offset: 0x00005484
		protected void ExistingInit()
		{
			this.DetermineCurSizeRollBackups();
			this.RollOverIfDateBoundaryCrossing();
			if (!base.AppendToFile)
			{
				bool flag = false;
				string nextOutputFileName = this.GetNextOutputFileName(this.m_baseFileName);
				using (base.SecurityContext.Impersonate(this))
				{
					flag = global::System.IO.File.Exists(nextOutputFileName);
				}
				if (flag)
				{
					if (this.m_maxSizeRollBackups == 0)
					{
						LogLog.Debug(RollingFileAppender.declaringType, "Output file [" + nextOutputFileName + "] already exists. MaxSizeRollBackups is 0; cannot roll. Overwriting existing file.");
						return;
					}
					LogLog.Debug(RollingFileAppender.declaringType, "Output file [" + nextOutputFileName + "] already exists. Not appending to file. Rolling existing file out of the way.");
					this.RollOverRenameFiles(nextOutputFileName);
				}
			}
		}

		/// <summary>
		/// Does the work of bumping the 'current' file counter higher
		/// to the highest count when an incremental file name is seen.
		/// The highest count is either the first file (when count direction
		/// is greater than 0) or the last file (when count direction less than 0).
		/// In either case, we want to know the highest count that is present.
		/// </summary>
		/// <param name="baseFile"></param>
		/// <param name="curFileName"></param>
		// Token: 0x0600021F RID: 543 RVA: 0x0000732C File Offset: 0x0000552C
		private void InitializeFromOneFile(string baseFile, string curFileName)
		{
			if (!curFileName.StartsWith(Path.GetFileNameWithoutExtension(baseFile)))
			{
				return;
			}
			if (curFileName.Equals(baseFile))
			{
				return;
			}
			if (this.m_rollDate && !this.m_staticLogFileName)
			{
				string text = this.m_dateTime.Now.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo);
				string text2 = (this.m_preserveLogFileNameExtension ? (Path.GetFileNameWithoutExtension(baseFile) + text) : (baseFile + text));
				string text3 = (this.m_preserveLogFileNameExtension ? Path.GetExtension(baseFile) : "");
				if (!curFileName.StartsWith(text2) || !curFileName.EndsWith(text3))
				{
					LogLog.Debug(RollingFileAppender.declaringType, "Ignoring file [" + curFileName + "] because it is from a different date period");
					return;
				}
			}
			try
			{
				int backUpIndex = this.GetBackUpIndex(curFileName);
				if (backUpIndex > this.m_curSizeRollBackups)
				{
					if (this.m_maxSizeRollBackups != 0)
					{
						if (-1 == this.m_maxSizeRollBackups)
						{
							this.m_curSizeRollBackups = backUpIndex;
						}
						else if (this.m_countDirection >= 0)
						{
							this.m_curSizeRollBackups = backUpIndex;
						}
						else if (backUpIndex <= this.m_maxSizeRollBackups)
						{
							this.m_curSizeRollBackups = backUpIndex;
						}
					}
					LogLog.Debug(RollingFileAppender.declaringType, string.Concat(new object[] { "File name [", curFileName, "] moves current count to [", this.m_curSizeRollBackups, "]" }));
				}
			}
			catch (FormatException)
			{
				LogLog.Debug(RollingFileAppender.declaringType, "Encountered a backup file not ending in .x [" + curFileName + "]");
			}
		}

		/// <summary>
		/// Attempts to extract a number from the end of the file name that indicates
		/// the number of the times the file has been rolled over.
		/// </summary>
		/// <remarks>
		/// Certain date pattern extensions like yyyyMMdd will be parsed as valid backup indexes.
		/// </remarks>
		/// <param name="curFileName"></param>
		/// <returns></returns>
		// Token: 0x06000220 RID: 544 RVA: 0x000074B0 File Offset: 0x000056B0
		private int GetBackUpIndex(string curFileName)
		{
			int num = -1;
			string text = curFileName;
			if (this.m_preserveLogFileNameExtension)
			{
				text = Path.GetFileNameWithoutExtension(text);
			}
			int num2 = text.LastIndexOf(".");
			if (num2 > 0)
			{
				SystemInfo.TryParse(text.Substring(num2 + 1), out num);
			}
			return num;
		}

		/// <summary>
		/// Takes a list of files and a base file name, and looks for 
		/// 'incremented' versions of the base file.  Bumps the max
		/// count up to the highest count seen.
		/// </summary>
		/// <param name="baseFile"></param>
		/// <param name="arrayFiles"></param>
		// Token: 0x06000221 RID: 545 RVA: 0x000074F4 File Offset: 0x000056F4
		private void InitializeRollBackups(string baseFile, ArrayList arrayFiles)
		{
			if (arrayFiles != null)
			{
				string text = baseFile.ToLower(CultureInfo.InvariantCulture);
				foreach (object obj in arrayFiles)
				{
					string text2 = (string)obj;
					this.InitializeFromOneFile(text, text2.ToLower(CultureInfo.InvariantCulture));
				}
			}
		}

		/// <summary>
		/// Calculates the RollPoint for the datePattern supplied.
		/// </summary>
		/// <param name="datePattern">the date pattern to calculate the check period for</param>
		/// <returns>The RollPoint that is most accurate for the date pattern supplied</returns>
		/// <remarks>
		/// Essentially the date pattern is examined to determine what the
		/// most suitable roll point is. The roll point chosen is the roll point
		/// with the smallest period that can be detected using the date pattern
		/// supplied. i.e. if the date pattern only outputs the year, month, day 
		/// and hour then the smallest roll point that can be detected would be
		/// and hourly roll point as minutes could not be detected.
		/// </remarks>
		// Token: 0x06000222 RID: 546 RVA: 0x00007564 File Offset: 0x00005764
		private RollingFileAppender.RollPoint ComputeCheckPeriod(string datePattern)
		{
			string text = RollingFileAppender.s_date1970.ToString(datePattern, DateTimeFormatInfo.InvariantInfo);
			for (int i = 0; i <= 5; i++)
			{
				string text2 = this.NextCheckDate(RollingFileAppender.s_date1970, (RollingFileAppender.RollPoint)i).ToString(datePattern, DateTimeFormatInfo.InvariantInfo);
				LogLog.Debug(RollingFileAppender.declaringType, string.Concat(new object[] { "Type = [", i, "], r0 = [", text, "], r1 = [", text2, "]" }));
				if (text != null && text2 != null && !text.Equals(text2))
				{
					return (RollingFileAppender.RollPoint)i;
				}
			}
			return RollingFileAppender.RollPoint.InvalidRollPoint;
		}

		/// <summary>
		/// Initialize the appender based on the options set
		/// </summary>
		/// <remarks>
		/// <para>
		/// This is part of the <see cref="T:log4net.Core.IOptionHandler" /> delayed object
		/// activation scheme. The <see cref="M:log4net.Appender.RollingFileAppender.ActivateOptions" /> method must 
		/// be called on this object after the configuration properties have
		/// been set. Until <see cref="M:log4net.Appender.RollingFileAppender.ActivateOptions" /> is called this
		/// object is in an undefined state and must not be used. 
		/// </para>
		/// <para>
		/// If any of the configuration properties are modified then 
		/// <see cref="M:log4net.Appender.RollingFileAppender.ActivateOptions" /> must be called again.
		/// </para>
		/// <para>
		/// Sets initial conditions including date/time roll over information, first check,
		/// scheduledFilename, and calls <see cref="M:log4net.Appender.RollingFileAppender.ExistingInit" /> to initialize
		/// the current number of backups.
		/// </para>
		/// </remarks>
		// Token: 0x06000223 RID: 547 RVA: 0x00007618 File Offset: 0x00005818
		public override void ActivateOptions()
		{
			if (this.m_dateTime == null)
			{
				this.m_dateTime = new RollingFileAppender.LocalDateTime();
			}
			if (this.m_rollDate && this.m_datePattern != null)
			{
				this.m_now = this.m_dateTime.Now;
				this.m_rollPoint = this.ComputeCheckPeriod(this.m_datePattern);
				if (this.m_rollPoint == RollingFileAppender.RollPoint.InvalidRollPoint)
				{
					throw new ArgumentException("Invalid RollPoint, unable to parse [" + this.m_datePattern + "]");
				}
				this.m_nextCheck = this.NextCheckDate(this.m_now, this.m_rollPoint);
			}
			else if (this.m_rollDate)
			{
				this.ErrorHandler.Error("Either DatePattern or rollingStyle options are not set for [" + base.Name + "].");
			}
			if (base.SecurityContext == null)
			{
				base.SecurityContext = SecurityContextProvider.DefaultProvider.CreateSecurityContext(this);
			}
			using (base.SecurityContext.Impersonate(this))
			{
				base.File = FileAppender.ConvertToFullPath(base.File.Trim());
				this.m_baseFileName = base.File;
			}
			this.m_mutexForRolling = new Mutex(false, this.m_baseFileName.Replace("\\", "_").Replace(":", "_").Replace("/", "_"));
			if (this.m_rollDate && this.File != null && this.m_scheduledFilename == null)
			{
				this.m_scheduledFilename = this.CombinePath(this.File, this.m_now.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo));
			}
			this.ExistingInit();
			base.ActivateOptions();
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="path1"></param>
		/// <param name="path2">.1, .2, .3, etc.</param>
		/// <returns></returns>
		// Token: 0x06000224 RID: 548 RVA: 0x000077C0 File Offset: 0x000059C0
		private string CombinePath(string path1, string path2)
		{
			string extension = Path.GetExtension(path1);
			if (this.m_preserveLogFileNameExtension && extension.Length > 0)
			{
				return Path.Combine(Path.GetDirectoryName(path1), Path.GetFileNameWithoutExtension(path1) + path2 + extension);
			}
			return path1 + path2;
		}

		/// <summary>
		/// Rollover the file(s) to date/time tagged file(s).
		/// </summary>
		/// <param name="fileIsOpen">set to true if the file to be rolled is currently open</param>
		/// <remarks>
		/// <para>
		/// Rollover the file(s) to date/time tagged file(s).
		/// Resets curSizeRollBackups. 
		/// If fileIsOpen is set then the new file is opened (through SafeOpenFile).
		/// </para>
		/// </remarks>
		// Token: 0x06000225 RID: 549 RVA: 0x00007808 File Offset: 0x00005A08
		protected void RollOverTime(bool fileIsOpen)
		{
			if (this.m_staticLogFileName)
			{
				if (this.m_datePattern == null)
				{
					this.ErrorHandler.Error("Missing DatePattern option in rollOver().");
					return;
				}
				string text = this.m_now.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo);
				if (this.m_scheduledFilename.Equals(this.CombinePath(this.File, text)))
				{
					this.ErrorHandler.Error("Compare " + this.m_scheduledFilename + " : " + this.CombinePath(this.File, text));
					return;
				}
				if (fileIsOpen)
				{
					base.CloseFile();
				}
				for (int i = 1; i <= this.m_curSizeRollBackups; i++)
				{
					string text2 = this.CombinePath(this.File, "." + i);
					string text3 = this.CombinePath(this.m_scheduledFilename, "." + i);
					this.RollFile(text2, text3);
				}
				this.RollFile(this.File, this.m_scheduledFilename);
			}
			this.m_curSizeRollBackups = 0;
			this.m_scheduledFilename = this.CombinePath(this.File, this.m_now.ToString(this.m_datePattern, DateTimeFormatInfo.InvariantInfo));
			if (fileIsOpen)
			{
				this.SafeOpenFile(this.m_baseFileName, false);
			}
		}

		/// <summary>
		/// Renames file <paramref name="fromFile" /> to file <paramref name="toFile" />.
		/// </summary>
		/// <param name="fromFile">Name of existing file to roll.</param>
		/// <param name="toFile">New name for file.</param>
		/// <remarks>
		/// <para>
		/// Renames file <paramref name="fromFile" /> to file <paramref name="toFile" />. It
		/// also checks for existence of target file and deletes if it does.
		/// </para>
		/// </remarks>
		// Token: 0x06000226 RID: 550 RVA: 0x00007948 File Offset: 0x00005B48
		protected void RollFile(string fromFile, string toFile)
		{
			if (this.FileExists(fromFile))
			{
				this.DeleteFile(toFile);
				try
				{
					LogLog.Debug(RollingFileAppender.declaringType, string.Concat(new string[] { "Moving [", fromFile, "] -> [", toFile, "]" }));
					using (base.SecurityContext.Impersonate(this))
					{
						global::System.IO.File.Move(fromFile, toFile);
					}
					return;
				}
				catch (Exception ex)
				{
					this.ErrorHandler.Error(string.Concat(new string[] { "Exception while rolling file [", fromFile, "] -> [", toFile, "]" }), ex, ErrorCode.GenericFailure);
					return;
				}
			}
			LogLog.Warn(RollingFileAppender.declaringType, string.Concat(new string[] { "Cannot RollFile [", fromFile, "] -> [", toFile, "]. Source does not exist" }));
		}

		/// <summary>
		/// Test if a file exists at a specified path
		/// </summary>
		/// <param name="path">the path to the file</param>
		/// <returns>true if the file exists</returns>
		/// <remarks>
		/// <para>
		/// Test if a file exists at a specified path
		/// </para>
		/// </remarks>
		// Token: 0x06000227 RID: 551 RVA: 0x00007A58 File Offset: 0x00005C58
		protected bool FileExists(string path)
		{
			bool flag;
			using (base.SecurityContext.Impersonate(this))
			{
				flag = global::System.IO.File.Exists(path);
			}
			return flag;
		}

		/// <summary>
		/// Deletes the specified file if it exists.
		/// </summary>
		/// <param name="fileName">The file to delete.</param>
		/// <remarks>
		/// <para>
		/// Delete a file if is exists.
		/// The file is first moved to a new filename then deleted.
		/// This allows the file to be removed even when it cannot
		/// be deleted, but it still can be moved.
		/// </para>
		/// </remarks>
		// Token: 0x06000228 RID: 552 RVA: 0x00007A98 File Offset: 0x00005C98
		protected void DeleteFile(string fileName)
		{
			if (this.FileExists(fileName))
			{
				string text = fileName;
				string text2 = string.Concat(new object[]
				{
					fileName,
					".",
					Environment.TickCount,
					".DeletePending"
				});
				try
				{
					using (base.SecurityContext.Impersonate(this))
					{
						global::System.IO.File.Move(fileName, text2);
					}
					text = text2;
				}
				catch (Exception ex)
				{
					LogLog.Debug(RollingFileAppender.declaringType, string.Concat(new string[] { "Exception while moving file to be deleted [", fileName, "] -> [", text2, "]" }), ex);
				}
				try
				{
					using (base.SecurityContext.Impersonate(this))
					{
						global::System.IO.File.Delete(text);
					}
					LogLog.Debug(RollingFileAppender.declaringType, "Deleted file [" + fileName + "]");
				}
				catch (Exception ex2)
				{
					if (text == fileName)
					{
						this.ErrorHandler.Error("Exception while deleting file [" + text + "]", ex2, ErrorCode.GenericFailure);
					}
					else
					{
						LogLog.Debug(RollingFileAppender.declaringType, "Exception while deleting temp file [" + text + "]", ex2);
					}
				}
			}
		}

		/// <summary>
		/// Implements file roll base on file size.
		/// </summary>
		/// <remarks>
		/// <para>
		/// If the maximum number of size based backups is reached
		/// (<c>curSizeRollBackups == maxSizeRollBackups</c>) then the oldest
		/// file is deleted -- its index determined by the sign of countDirection.
		/// If <c>countDirection</c> &lt; 0, then files
		/// {<c>File.1</c>, ..., <c>File.curSizeRollBackups -1</c>}
		/// are renamed to {<c>File.2</c>, ...,
		/// <c>File.curSizeRollBackups</c>}. Moreover, <c>File</c> is
		/// renamed <c>File.1</c> and closed.
		/// </para>
		/// <para>
		/// A new file is created to receive further log output.
		/// </para>
		/// <para>
		/// If <c>maxSizeRollBackups</c> is equal to zero, then the
		/// <c>File</c> is truncated with no backup files created.
		/// </para>
		/// <para>
		/// If <c>maxSizeRollBackups</c> &lt; 0, then <c>File</c> is
		/// renamed if needed and no files are deleted.
		/// </para>
		/// </remarks>
		// Token: 0x06000229 RID: 553 RVA: 0x00007C0C File Offset: 0x00005E0C
		protected void RollOverSize()
		{
			base.CloseFile();
			LogLog.Debug(RollingFileAppender.declaringType, "rolling over count [" + ((CountingQuietTextWriter)base.QuietWriter).Count + "]");
			LogLog.Debug(RollingFileAppender.declaringType, "maxSizeRollBackups [" + this.m_maxSizeRollBackups + "]");
			LogLog.Debug(RollingFileAppender.declaringType, "curSizeRollBackups [" + this.m_curSizeRollBackups + "]");
			LogLog.Debug(RollingFileAppender.declaringType, "countDirection [" + this.m_countDirection + "]");
			this.RollOverRenameFiles(this.File);
			if (!this.m_staticLogFileName && this.m_countDirection >= 0)
			{
				this.m_curSizeRollBackups++;
			}
			this.SafeOpenFile(this.m_baseFileName, false);
		}

		/// <summary>
		/// Implements file roll.
		/// </summary>
		/// <param name="baseFileName">the base name to rename</param>
		/// <remarks>
		/// <para>
		/// If the maximum number of size based backups is reached
		/// (<c>curSizeRollBackups == maxSizeRollBackups</c>) then the oldest
		/// file is deleted -- its index determined by the sign of countDirection.
		/// If <c>countDirection</c> &lt; 0, then files
		/// {<c>File.1</c>, ..., <c>File.curSizeRollBackups -1</c>}
		/// are renamed to {<c>File.2</c>, ...,
		/// <c>File.curSizeRollBackups</c>}. 
		/// </para>
		/// <para>
		/// If <c>maxSizeRollBackups</c> is equal to zero, then the
		/// <c>File</c> is truncated with no backup files created.
		/// </para>
		/// <para>
		/// If <c>maxSizeRollBackups</c> &lt; 0, then <c>File</c> is
		/// renamed if needed and no files are deleted.
		/// </para>
		/// <para>
		/// This is called by <see cref="M:log4net.Appender.RollingFileAppender.RollOverSize" /> to rename the files.
		/// </para>
		/// </remarks>
		// Token: 0x0600022A RID: 554 RVA: 0x00007CF4 File Offset: 0x00005EF4
		protected void RollOverRenameFiles(string baseFileName)
		{
			if (this.m_maxSizeRollBackups != 0)
			{
				if (this.m_countDirection < 0)
				{
					if (this.m_curSizeRollBackups == this.m_maxSizeRollBackups)
					{
						this.DeleteFile(this.CombinePath(baseFileName, "." + this.m_maxSizeRollBackups));
						this.m_curSizeRollBackups--;
					}
					for (int i = this.m_curSizeRollBackups; i >= 1; i--)
					{
						this.RollFile(this.CombinePath(baseFileName, "." + i), this.CombinePath(baseFileName, "." + (i + 1)));
					}
					this.m_curSizeRollBackups++;
					this.RollFile(baseFileName, this.CombinePath(baseFileName, ".1"));
					return;
				}
				if (this.m_curSizeRollBackups >= this.m_maxSizeRollBackups && this.m_maxSizeRollBackups > 0)
				{
					int num = this.m_curSizeRollBackups - this.m_maxSizeRollBackups;
					if (this.m_staticLogFileName)
					{
						num++;
					}
					string text = baseFileName;
					if (!this.m_staticLogFileName)
					{
						int num2 = text.LastIndexOf(".");
						if (num2 >= 0)
						{
							text = text.Substring(0, num2);
						}
					}
					this.DeleteFile(this.CombinePath(text, "." + num));
				}
				if (this.m_staticLogFileName)
				{
					this.m_curSizeRollBackups++;
					this.RollFile(baseFileName, this.CombinePath(baseFileName, "." + this.m_curSizeRollBackups));
				}
			}
		}

		/// <summary>
		/// Get the start time of the next window for the current rollpoint
		/// </summary>
		/// <param name="currentDateTime">the current date</param>
		/// <param name="rollPoint">the type of roll point we are working with</param>
		/// <returns>the start time for the next roll point an interval after the currentDateTime date</returns>
		/// <remarks>
		/// <para>
		/// Returns the date of the next roll point after the currentDateTime date passed to the method.
		/// </para>
		/// <para>
		/// The basic strategy is to subtract the time parts that are less significant
		/// than the rollpoint from the current time. This should roll the time back to
		/// the start of the time window for the current rollpoint. Then we add 1 window
		/// worth of time and get the start time of the next window for the rollpoint.
		/// </para>
		/// </remarks>
		// Token: 0x0600022B RID: 555 RVA: 0x00007E6C File Offset: 0x0000606C
		protected DateTime NextCheckDate(DateTime currentDateTime, RollingFileAppender.RollPoint rollPoint)
		{
			DateTime dateTime = currentDateTime;
			switch (rollPoint)
			{
			case RollingFileAppender.RollPoint.TopOfMinute:
				dateTime = dateTime.AddMilliseconds((double)(-(double)dateTime.Millisecond));
				dateTime = dateTime.AddSeconds((double)(-(double)dateTime.Second));
				dateTime = dateTime.AddMinutes(1.0);
				break;
			case RollingFileAppender.RollPoint.TopOfHour:
				dateTime = dateTime.AddMilliseconds((double)(-(double)dateTime.Millisecond));
				dateTime = dateTime.AddSeconds((double)(-(double)dateTime.Second));
				dateTime = dateTime.AddMinutes((double)(-(double)dateTime.Minute));
				dateTime = dateTime.AddHours(1.0);
				break;
			case RollingFileAppender.RollPoint.HalfDay:
				dateTime = dateTime.AddMilliseconds((double)(-(double)dateTime.Millisecond));
				dateTime = dateTime.AddSeconds((double)(-(double)dateTime.Second));
				dateTime = dateTime.AddMinutes((double)(-(double)dateTime.Minute));
				if (dateTime.Hour < 12)
				{
					dateTime = dateTime.AddHours((double)(12 - dateTime.Hour));
				}
				else
				{
					dateTime = dateTime.AddHours((double)(-(double)dateTime.Hour));
					dateTime = dateTime.AddDays(1.0);
				}
				break;
			case RollingFileAppender.RollPoint.TopOfDay:
				dateTime = dateTime.AddMilliseconds((double)(-(double)dateTime.Millisecond));
				dateTime = dateTime.AddSeconds((double)(-(double)dateTime.Second));
				dateTime = dateTime.AddMinutes((double)(-(double)dateTime.Minute));
				dateTime = dateTime.AddHours((double)(-(double)dateTime.Hour));
				dateTime = dateTime.AddDays(1.0);
				break;
			case RollingFileAppender.RollPoint.TopOfWeek:
				dateTime = dateTime.AddMilliseconds((double)(-(double)dateTime.Millisecond));
				dateTime = dateTime.AddSeconds((double)(-(double)dateTime.Second));
				dateTime = dateTime.AddMinutes((double)(-(double)dateTime.Minute));
				dateTime = dateTime.AddHours((double)(-(double)dateTime.Hour));
				dateTime = dateTime.AddDays((double)((DayOfWeek)7 - dateTime.DayOfWeek));
				break;
			case RollingFileAppender.RollPoint.TopOfMonth:
				dateTime = dateTime.AddMilliseconds((double)(-(double)dateTime.Millisecond));
				dateTime = dateTime.AddSeconds((double)(-(double)dateTime.Second));
				dateTime = dateTime.AddMinutes((double)(-(double)dateTime.Minute));
				dateTime = dateTime.AddHours((double)(-(double)dateTime.Hour));
				dateTime = dateTime.AddDays((double)(1 - dateTime.Day));
				dateTime = dateTime.AddMonths(1);
				break;
			}
			return dateTime;
		}

		/// <summary>
		/// The fully qualified type of the RollingFileAppender class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x04000100 RID: 256
		private static readonly Type declaringType = typeof(RollingFileAppender);

		/// <summary>
		/// This object supplies the current date/time.  Allows test code to plug in
		/// a method to control this class when testing date/time based rolling. The default
		/// implementation uses the underlying value of DateTime.Now.
		/// </summary>
		// Token: 0x04000101 RID: 257
		private RollingFileAppender.IDateTime m_dateTime;

		/// <summary>
		/// The date pattern. By default, the pattern is set to <c>".yyyy-MM-dd"</c> 
		/// meaning daily rollover.
		/// </summary>
		// Token: 0x04000102 RID: 258
		private string m_datePattern = ".yyyy-MM-dd";

		/// <summary>
		/// The actual formatted filename that is currently being written to
		/// or will be the file transferred to on roll over
		/// (based on staticLogFileName).
		/// </summary>
		// Token: 0x04000103 RID: 259
		private string m_scheduledFilename;

		/// <summary>
		/// The timestamp when we shall next recompute the filename.
		/// </summary>
		// Token: 0x04000104 RID: 260
		private DateTime m_nextCheck = DateTime.MaxValue;

		/// <summary>
		/// Holds date of last roll over
		/// </summary>
		// Token: 0x04000105 RID: 261
		private DateTime m_now;

		/// <summary>
		/// The type of rolling done
		/// </summary>
		// Token: 0x04000106 RID: 262
		private RollingFileAppender.RollPoint m_rollPoint;

		/// <summary>
		/// The default maximum file size is 10MB
		/// </summary>
		// Token: 0x04000107 RID: 263
		private long m_maxFileSize = 10485760L;

		/// <summary>
		/// There is zero backup files by default
		/// </summary>
		// Token: 0x04000108 RID: 264
		private int m_maxSizeRollBackups;

		/// <summary>
		/// How many sized based backups have been made so far
		/// </summary>
		// Token: 0x04000109 RID: 265
		private int m_curSizeRollBackups;

		/// <summary>
		/// The rolling file count direction. 
		/// </summary>
		// Token: 0x0400010A RID: 266
		private int m_countDirection = -1;

		/// <summary>
		/// The rolling mode used in this appender.
		/// </summary>
		// Token: 0x0400010B RID: 267
		private RollingFileAppender.RollingMode m_rollingStyle = RollingFileAppender.RollingMode.Composite;

		/// <summary>
		/// Cache flag set if we are rolling by date.
		/// </summary>
		// Token: 0x0400010C RID: 268
		private bool m_rollDate = true;

		/// <summary>
		/// Cache flag set if we are rolling by size.
		/// </summary>
		// Token: 0x0400010D RID: 269
		private bool m_rollSize = true;

		/// <summary>
		/// Value indicating whether to always log to the same file.
		/// </summary>
		// Token: 0x0400010E RID: 270
		private bool m_staticLogFileName = true;

		/// <summary>
		/// Value indicating whether to preserve the file name extension when rolling.
		/// </summary>
		// Token: 0x0400010F RID: 271
		private bool m_preserveLogFileNameExtension;

		/// <summary>
		/// FileName provided in configuration.  Used for rolling properly
		/// </summary>
		// Token: 0x04000110 RID: 272
		private string m_baseFileName;

		/// <summary>
		/// A mutex that is used to lock rolling of files.
		/// </summary>
		// Token: 0x04000111 RID: 273
		private Mutex m_mutexForRolling;

		/// <summary>
		/// The 1st of January 1970 in UTC
		/// </summary>
		// Token: 0x04000112 RID: 274
		private static readonly DateTime s_date1970 = new DateTime(1970, 1, 1);

		/// <summary>
		/// Style of rolling to use
		/// </summary>
		/// <remarks>
		/// <para>
		/// Style of rolling to use
		/// </para>
		/// </remarks>
		// Token: 0x0200003C RID: 60
		public enum RollingMode
		{
			/// <summary>
			/// Roll files once per program execution
			/// </summary>
			/// <remarks>
			/// <para>
			/// Roll files once per program execution.
			/// Well really once each time this appender is
			/// configured.
			/// </para>
			/// <para>
			/// Setting this option also sets <c>AppendToFile</c> to
			/// <c>false</c> on the <c>RollingFileAppender</c>, otherwise
			/// this appender would just be a normal file appender.
			/// </para>
			/// </remarks>
			// Token: 0x04000114 RID: 276
			Once,
			/// <summary>
			/// Roll files based only on the size of the file
			/// </summary>
			// Token: 0x04000115 RID: 277
			Size,
			/// <summary>
			/// Roll files based only on the date
			/// </summary>
			// Token: 0x04000116 RID: 278
			Date,
			/// <summary>
			/// Roll files based on both the size and date of the file
			/// </summary>
			// Token: 0x04000117 RID: 279
			Composite
		}

		/// <summary>
		/// The code assumes that the following 'time' constants are in a increasing sequence.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The code assumes that the following 'time' constants are in a increasing sequence.
		/// </para>
		/// </remarks>
		// Token: 0x0200003D RID: 61
		protected enum RollPoint
		{
			/// <summary>
			/// Roll the log not based on the date
			/// </summary>
			// Token: 0x04000119 RID: 281
			InvalidRollPoint = -1,
			/// <summary>
			/// Roll the log for each minute
			/// </summary>
			// Token: 0x0400011A RID: 282
			TopOfMinute,
			/// <summary>
			/// Roll the log for each hour
			/// </summary>
			// Token: 0x0400011B RID: 283
			TopOfHour,
			/// <summary>
			/// Roll the log twice a day (midday and midnight)
			/// </summary>
			// Token: 0x0400011C RID: 284
			HalfDay,
			/// <summary>
			/// Roll the log each day (midnight)
			/// </summary>
			// Token: 0x0400011D RID: 285
			TopOfDay,
			/// <summary>
			/// Roll the log each week
			/// </summary>
			// Token: 0x0400011E RID: 286
			TopOfWeek,
			/// <summary>
			/// Roll the log each month
			/// </summary>
			// Token: 0x0400011F RID: 287
			TopOfMonth
		}

		/// <summary>
		/// This interface is used to supply Date/Time information to the <see cref="T:log4net.Appender.RollingFileAppender" />.
		/// </summary>
		/// <remarks>
		/// This interface is used to supply Date/Time information to the <see cref="T:log4net.Appender.RollingFileAppender" />.
		/// Used primarily to allow test classes to plug themselves in so they can
		/// supply test date/times.
		/// </remarks>
		// Token: 0x0200003E RID: 62
		public interface IDateTime
		{
			/// <summary>
			/// Gets the <i>current</i> time.
			/// </summary>
			/// <value>The <i>current</i> time.</value>
			/// <remarks>
			/// <para>
			/// Gets the <i>current</i> time.
			/// </para>
			/// </remarks>
			// Token: 0x17000084 RID: 132
			// (get) Token: 0x0600022D RID: 557
			DateTime Now { get; }
		}

		/// <summary>
		/// Default implementation of <see cref="T:log4net.Appender.RollingFileAppender.IDateTime" /> that returns the current time.
		/// </summary>
		// Token: 0x0200003F RID: 63
		private class LocalDateTime : RollingFileAppender.IDateTime
		{
			/// <summary>
			/// Gets the <b>current</b> time.
			/// </summary>
			/// <value>The <b>current</b> time.</value>
			/// <remarks>
			/// <para>
			/// Gets the <b>current</b> time.
			/// </para>
			/// </remarks>
			// Token: 0x17000085 RID: 133
			// (get) Token: 0x0600022E RID: 558 RVA: 0x000080D2 File Offset: 0x000062D2
			public DateTime Now
			{
				get
				{
					return DateTime.Now;
				}
			}
		}

		/// <summary>
		/// Implementation of <see cref="T:log4net.Appender.RollingFileAppender.IDateTime" /> that returns the current time as the coordinated universal time (UTC).
		/// </summary>
		// Token: 0x02000040 RID: 64
		private class UniversalDateTime : RollingFileAppender.IDateTime
		{
			/// <summary>
			/// Gets the <b>current</b> time.
			/// </summary>
			/// <value>The <b>current</b> time.</value>
			/// <remarks>
			/// <para>
			/// Gets the <b>current</b> time.
			/// </para>
			/// </remarks>
			// Token: 0x17000086 RID: 134
			// (get) Token: 0x06000230 RID: 560 RVA: 0x000080E1 File Offset: 0x000062E1
			public DateTime Now
			{
				get
				{
					return DateTime.UtcNow;
				}
			}
		}
	}
}
