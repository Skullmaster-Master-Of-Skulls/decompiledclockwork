using System;
using System.IO;
using log4net.Core;
using log4net.Layout;
using log4net.Util;

namespace log4net.Appender
{
	/// <summary>
	/// Sends logging events to a <see cref="T:System.IO.TextWriter" />.
	/// </summary>
	/// <remarks>
	/// <para>
	/// An Appender that writes to a <see cref="T:System.IO.TextWriter" />.
	/// </para>
	/// <para>
	/// This appender may be used stand alone if initialized with an appropriate
	/// writer, however it is typically used as a base class for an appender that
	/// can open a <see cref="T:System.IO.TextWriter" /> to write to.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	/// <author>Douglas de la Torre</author>
	// Token: 0x02000021 RID: 33
	public class TextWriterAppender : AppenderSkeleton
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Appender.TextWriterAppender" /> class.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Default constructor.
		/// </para>
		/// </remarks>
		// Token: 0x0600011F RID: 287 RVA: 0x00004A44 File Offset: 0x00002C44
		public TextWriterAppender()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Appender.TextWriterAppender" /> class and
		/// sets the output destination to a new <see cref="T:System.IO.StreamWriter" /> initialized 
		/// with the specified <see cref="T:System.IO.Stream" />.
		/// </summary>
		/// <param name="layout">The layout to use with this appender.</param>
		/// <param name="os">The <see cref="T:System.IO.Stream" /> to output to.</param>
		/// <remarks>
		/// <para>
		/// Obsolete constructor.
		/// </para>
		/// </remarks>
		// Token: 0x06000120 RID: 288 RVA: 0x00004A53 File Offset: 0x00002C53
		[Obsolete("Instead use the default constructor and set the Layout & Writer properties")]
		public TextWriterAppender(ILayout layout, Stream os)
			: this(layout, new StreamWriter(os))
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Appender.TextWriterAppender" /> class and sets
		/// the output destination to the specified <see cref="T:System.IO.StreamWriter" />.
		/// </summary>
		/// <param name="layout">The layout to use with this appender</param>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> to output to</param>
		/// <remarks>
		/// The <see cref="T:System.IO.TextWriter" /> must have been previously opened.
		/// </remarks>
		/// <remarks>
		/// <para>
		/// Obsolete constructor.
		/// </para>
		/// </remarks>
		// Token: 0x06000121 RID: 289 RVA: 0x00004A62 File Offset: 0x00002C62
		[Obsolete("Instead use the default constructor and set the Layout & Writer properties")]
		public TextWriterAppender(ILayout layout, TextWriter writer)
		{
			this.Layout = layout;
			this.Writer = writer;
		}

		/// <summary>
		/// Gets or set whether the appender will flush at the end 
		/// of each append operation.
		/// </summary>
		/// <value>
		/// <para>
		/// The default behavior is to flush at the end of each 
		/// append operation.
		/// </para>
		/// <para>
		/// If this option is set to <c>false</c>, then the underlying 
		/// stream can defer persisting the logging event to a later 
		/// time.
		/// </para>
		/// </value>
		/// <remarks>
		/// Avoiding the flush operation at the end of each append results in
		/// a performance gain of 10 to 20 percent. However, there is safety
		/// trade-off involved in skipping flushing. Indeed, when flushing is
		/// skipped, then it is likely that the last few log events will not
		/// be recorded on disk when the application exits. This is a high
		/// price to pay even for a 20% performance gain.
		/// </remarks>
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00004A7F File Offset: 0x00002C7F
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00004A87 File Offset: 0x00002C87
		public bool ImmediateFlush
		{
			get
			{
				return this.m_immediateFlush;
			}
			set
			{
				this.m_immediateFlush = value;
			}
		}

		/// <summary>
		/// Sets the <see cref="T:System.IO.TextWriter" /> where the log output will go.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The specified <see cref="T:System.IO.TextWriter" /> must be open and writable.
		/// </para>
		/// <para>
		/// The <see cref="T:System.IO.TextWriter" /> will be closed when the appender 
		/// instance is closed.
		/// </para>
		/// <para>
		/// <b>Note:</b> Logging to an unopened <see cref="T:System.IO.TextWriter" /> will fail.
		/// </para>
		/// </remarks>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00004A90 File Offset: 0x00002C90
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00004A98 File Offset: 0x00002C98
		public virtual TextWriter Writer
		{
			get
			{
				return this.m_qtw;
			}
			set
			{
				lock (this)
				{
					this.Reset();
					if (value != null)
					{
						this.m_qtw = new QuietTextWriter(value, this.ErrorHandler);
						this.WriteHeader();
					}
				}
			}
		}

		/// <summary>
		/// This method determines if there is a sense in attempting to append.
		/// </summary>
		/// <remarks>
		/// <para>
		/// This method checks if an output target has been set and if a
		/// layout has been set. 
		/// </para>
		/// </remarks>
		/// <returns><c>false</c> if any of the preconditions fail.</returns>
		// Token: 0x06000126 RID: 294 RVA: 0x00004AF0 File Offset: 0x00002CF0
		protected override bool PreAppendCheck()
		{
			if (!base.PreAppendCheck())
			{
				return false;
			}
			if (this.m_qtw == null)
			{
				this.PrepareWriter();
				if (this.m_qtw == null)
				{
					this.ErrorHandler.Error("No output stream or file set for the appender named [" + base.Name + "].");
					return false;
				}
			}
			if (this.m_qtw.Closed)
			{
				this.ErrorHandler.Error("Output stream for appender named [" + base.Name + "] has been closed.");
				return false;
			}
			return true;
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
		// Token: 0x06000127 RID: 295 RVA: 0x00004B6F File Offset: 0x00002D6F
		protected override void Append(LoggingEvent loggingEvent)
		{
			base.RenderLoggingEvent(this.m_qtw, loggingEvent);
			if (this.m_immediateFlush)
			{
				this.m_qtw.Flush();
			}
		}

		/// <summary>
		/// This method is called by the <see cref="M:AppenderSkeleton.DoAppend(LoggingEvent[])" />
		/// method. 
		/// </summary>
		/// <param name="loggingEvents">The array of events to log.</param>
		/// <remarks>
		/// <para>
		/// This method writes all the bulk logged events to the output writer
		/// before flushing the stream.
		/// </para>
		/// </remarks>
		// Token: 0x06000128 RID: 296 RVA: 0x00004B94 File Offset: 0x00002D94
		protected override void Append(LoggingEvent[] loggingEvents)
		{
			foreach (LoggingEvent loggingEvent in loggingEvents)
			{
				base.RenderLoggingEvent(this.m_qtw, loggingEvent);
			}
			if (this.m_immediateFlush)
			{
				this.m_qtw.Flush();
			}
		}

		/// <summary>
		/// Close this appender instance. The underlying stream or writer is also closed.
		/// </summary>
		/// <remarks>
		/// Closed appenders cannot be reused.
		/// </remarks>
		// Token: 0x06000129 RID: 297 RVA: 0x00004BD8 File Offset: 0x00002DD8
		protected override void OnClose()
		{
			lock (this)
			{
				this.Reset();
			}
		}

		/// <summary>
		/// Gets or set the <see cref="T:log4net.Core.IErrorHandler" /> and the underlying 
		/// <see cref="T:log4net.Util.QuietTextWriter" />, if any, for this appender. 
		/// </summary>
		/// <value>
		/// The <see cref="T:log4net.Core.IErrorHandler" /> for this appender.
		/// </value>
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00004C14 File Offset: 0x00002E14
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00004C1C File Offset: 0x00002E1C
		public override IErrorHandler ErrorHandler
		{
			get
			{
				return base.ErrorHandler;
			}
			set
			{
				lock (this)
				{
					if (value == null)
					{
						LogLog.Warn(TextWriterAppender.declaringType, "TextWriterAppender: You have tried to set a null error-handler.");
					}
					else
					{
						base.ErrorHandler = value;
						if (this.m_qtw != null)
						{
							this.m_qtw.ErrorHandler = value;
						}
					}
				}
			}
		}

		/// <summary>
		/// This appender requires a <see cref="N:log4net.Layout" /> to be set.
		/// </summary>
		/// <value><c>true</c></value>
		/// <remarks>
		/// <para>
		/// This appender requires a <see cref="N:log4net.Layout" /> to be set.
		/// </para>
		/// </remarks>
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00004C80 File Offset: 0x00002E80
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Writes the footer and closes the underlying <see cref="T:System.IO.TextWriter" />.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Writes the footer and closes the underlying <see cref="T:System.IO.TextWriter" />.
		/// </para>
		/// </remarks>
		// Token: 0x0600012D RID: 301 RVA: 0x00004C83 File Offset: 0x00002E83
		protected virtual void WriteFooterAndCloseWriter()
		{
			this.WriteFooter();
			this.CloseWriter();
		}

		/// <summary>
		/// Closes the underlying <see cref="T:System.IO.TextWriter" />.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Closes the underlying <see cref="T:System.IO.TextWriter" />.
		/// </para>
		/// </remarks>
		// Token: 0x0600012E RID: 302 RVA: 0x00004C94 File Offset: 0x00002E94
		protected virtual void CloseWriter()
		{
			if (this.m_qtw != null)
			{
				try
				{
					this.m_qtw.Close();
				}
				catch (Exception ex)
				{
					this.ErrorHandler.Error("Could not close writer [" + this.m_qtw + "]", ex);
				}
			}
		}

		/// <summary>
		/// Clears internal references to the underlying <see cref="T:System.IO.TextWriter" /> 
		/// and other variables.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Subclasses can override this method for an alternate closing behavior.
		/// </para>
		/// </remarks>
		// Token: 0x0600012F RID: 303 RVA: 0x00004CEC File Offset: 0x00002EEC
		protected virtual void Reset()
		{
			this.WriteFooterAndCloseWriter();
			this.m_qtw = null;
		}

		/// <summary>
		/// Writes a footer as produced by the embedded layout's <see cref="P:log4net.Layout.ILayout.Footer" /> property.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Writes a footer as produced by the embedded layout's <see cref="P:log4net.Layout.ILayout.Footer" /> property.
		/// </para>
		/// </remarks>
		// Token: 0x06000130 RID: 304 RVA: 0x00004CFC File Offset: 0x00002EFC
		protected virtual void WriteFooter()
		{
			if (this.Layout != null && this.m_qtw != null && !this.m_qtw.Closed)
			{
				string footer = this.Layout.Footer;
				if (footer != null)
				{
					this.m_qtw.Write(footer);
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
		// Token: 0x06000131 RID: 305 RVA: 0x00004D44 File Offset: 0x00002F44
		protected virtual void WriteHeader()
		{
			if (this.Layout != null && this.m_qtw != null && !this.m_qtw.Closed)
			{
				string header = this.Layout.Header;
				if (header != null)
				{
					this.m_qtw.Write(header);
				}
			}
		}

		/// <summary>
		/// Called to allow a subclass to lazily initialize the writer
		/// </summary>
		/// <remarks>
		/// <para>
		/// This method is called when an event is logged and the <see cref="P:log4net.Appender.TextWriterAppender.Writer" /> or
		/// <see cref="P:log4net.Appender.TextWriterAppender.QuietWriter" /> have not been set. This allows a subclass to
		/// attempt to initialize the writer multiple times.
		/// </para>
		/// </remarks>
		// Token: 0x06000132 RID: 306 RVA: 0x00004D89 File Offset: 0x00002F89
		protected virtual void PrepareWriter()
		{
		}

		/// <summary>
		/// Gets or sets the <see cref="T:log4net.Util.QuietTextWriter" /> where logging events
		/// will be written to. 
		/// </summary>
		/// <value>
		/// The <see cref="T:log4net.Util.QuietTextWriter" /> where logging events are written.
		/// </value>
		/// <remarks>
		/// <para>
		/// This is the <see cref="T:log4net.Util.QuietTextWriter" /> where logging events
		/// will be written to. 
		/// </para>
		/// </remarks>
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00004D8B File Offset: 0x00002F8B
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00004D93 File Offset: 0x00002F93
		protected QuietTextWriter QuietWriter
		{
			get
			{
				return this.m_qtw;
			}
			set
			{
				this.m_qtw = value;
			}
		}

		/// <summary>
		/// Flushes any buffered log data.
		/// </summary>
		/// <param name="millisecondsTimeout">The maximum time to wait for logging events to be flushed.</param>
		/// <returns><c>True</c> if all logging events were flushed successfully, else <c>false</c>.</returns>
		// Token: 0x06000135 RID: 309 RVA: 0x00004D9C File Offset: 0x00002F9C
		public override bool Flush(int millisecondsTimeout)
		{
			if (this.m_immediateFlush)
			{
				return true;
			}
			lock (this)
			{
				this.m_qtw.Flush();
			}
			return true;
		}

		/// <summary>
		/// This is the <see cref="T:log4net.Util.QuietTextWriter" /> where logging events
		/// will be written to. 
		/// </summary>
		// Token: 0x04000081 RID: 129
		private QuietTextWriter m_qtw;

		/// <summary>
		/// Immediate flush means that the underlying <see cref="T:System.IO.TextWriter" /> 
		/// or output stream will be flushed at the end of each append operation.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Immediate flush is slower but ensures that each append request is 
		/// actually written. If <see cref="P:log4net.Appender.TextWriterAppender.ImmediateFlush" /> is set to
		/// <c>false</c>, then there is a good chance that the last few
		/// logging events are not actually persisted if and when the application 
		/// crashes.
		/// </para>
		/// <para>
		/// The default value is <c>true</c>.
		/// </para>
		/// </remarks>
		// Token: 0x04000082 RID: 130
		private bool m_immediateFlush = true;

		/// <summary>
		/// The fully qualified type of the TextWriterAppender class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x04000083 RID: 131
		private static readonly Type declaringType = typeof(TextWriterAppender);
	}
}
