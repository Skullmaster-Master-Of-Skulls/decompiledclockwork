using System;
using log4net.Core;
using log4net.Layout;
using log4net.Util;

namespace log4net.Appender
{
	/// <summary>
	/// Appends logging events to the console.
	/// </summary>
	/// <remarks>
	/// <para>
	/// ConsoleAppender appends log events to the standard output stream
	/// or the error output stream using a layout specified by the 
	/// user.
	/// </para>
	/// <para>
	/// By default, all output is written to the console's standard output stream.
	/// The <see cref="P:log4net.Appender.ConsoleAppender.Target" /> property can be set to direct the output to the
	/// error stream.
	/// </para>
	/// <para>
	/// NOTE: This appender writes each message to the <c>System.Console.Out</c> or 
	/// <c>System.Console.Error</c> that is set at the time the event is appended.
	/// Therefore it is possible to programmatically redirect the output of this appender 
	/// (for example NUnit does this to capture program output). While this is the desired
	/// behavior of this appender it may have security implications in your application. 
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x0200001D RID: 29
	public class ConsoleAppender : AppenderSkeleton
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Appender.ConsoleAppender" /> class.
		/// </summary>
		/// <remarks>
		/// The instance of the <see cref="T:log4net.Appender.ConsoleAppender" /> class is set up to write 
		/// to the standard output stream.
		/// </remarks>
		// Token: 0x060000F6 RID: 246 RVA: 0x000042E8 File Offset: 0x000024E8
		public ConsoleAppender()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Appender.ConsoleAppender" /> class
		/// with the specified layout.
		/// </summary>
		/// <param name="layout">the layout to use for this appender</param>
		/// <remarks>
		/// The instance of the <see cref="T:log4net.Appender.ConsoleAppender" /> class is set up to write 
		/// to the standard output stream.
		/// </remarks>
		// Token: 0x060000F7 RID: 247 RVA: 0x000042F0 File Offset: 0x000024F0
		[Obsolete("Instead use the default constructor and set the Layout property")]
		public ConsoleAppender(ILayout layout)
			: this(layout, false)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Appender.ConsoleAppender" /> class
		/// with the specified layout.
		/// </summary>
		/// <param name="layout">the layout to use for this appender</param>
		/// <param name="writeToErrorStream">flag set to <c>true</c> to write to the console error stream</param>
		/// <remarks>
		/// When <paramref name="writeToErrorStream" /> is set to <c>true</c>, output is written to
		/// the standard error output stream.  Otherwise, output is written to the standard
		/// output stream.
		/// </remarks>
		// Token: 0x060000F8 RID: 248 RVA: 0x000042FA File Offset: 0x000024FA
		[Obsolete("Instead use the default constructor and set the Layout & Target properties")]
		public ConsoleAppender(ILayout layout, bool writeToErrorStream)
		{
			this.Layout = layout;
			this.m_writeToErrorStream = writeToErrorStream;
		}

		/// <summary>
		/// Target is the value of the console output stream.
		/// This is either <c>"Console.Out"</c> or <c>"Console.Error"</c>.
		/// </summary>
		/// <value>
		/// Target is the value of the console output stream.
		/// This is either <c>"Console.Out"</c> or <c>"Console.Error"</c>.
		/// </value>
		/// <remarks>
		/// <para>
		/// Target is the value of the console output stream.
		/// This is either <c>"Console.Out"</c> or <c>"Console.Error"</c>.
		/// </para>
		/// </remarks>
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00004310 File Offset: 0x00002510
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00004328 File Offset: 0x00002528
		public virtual string Target
		{
			get
			{
				if (!this.m_writeToErrorStream)
				{
					return "Console.Out";
				}
				return "Console.Error";
			}
			set
			{
				string text = value.Trim();
				if (SystemInfo.EqualsIgnoringCase("Console.Error", text))
				{
					this.m_writeToErrorStream = true;
					return;
				}
				this.m_writeToErrorStream = false;
			}
		}

		/// <summary>
		/// This method is called by the <see cref="M:AppenderSkeleton.DoAppend(LoggingEvent)" /> method.
		/// </summary>
		/// <param name="loggingEvent">The event to log.</param>
		/// <remarks>
		/// <para>
		/// Writes the event to the console.
		/// </para>
		/// <para>
		/// The format of the output will depend on the appender's layout.
		/// </para>
		/// </remarks>
		// Token: 0x060000FB RID: 251 RVA: 0x00004358 File Offset: 0x00002558
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (this.m_writeToErrorStream)
			{
				Console.Error.Write(base.RenderLoggingEvent(loggingEvent));
				return;
			}
			Console.Write(base.RenderLoggingEvent(loggingEvent));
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
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00004380 File Offset: 0x00002580
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// The <see cref="P:log4net.Appender.ConsoleAppender.Target" /> to use when writing to the Console 
		/// standard output stream.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <see cref="P:log4net.Appender.ConsoleAppender.Target" /> to use when writing to the Console 
		/// standard output stream.
		/// </para>
		/// </remarks>
		// Token: 0x04000070 RID: 112
		public const string ConsoleOut = "Console.Out";

		/// <summary>
		/// The <see cref="P:log4net.Appender.ConsoleAppender.Target" /> to use when writing to the Console 
		/// standard error output stream.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <see cref="P:log4net.Appender.ConsoleAppender.Target" /> to use when writing to the Console 
		/// standard error output stream.
		/// </para>
		/// </remarks>
		// Token: 0x04000071 RID: 113
		public const string ConsoleError = "Console.Error";

		// Token: 0x04000072 RID: 114
		private bool m_writeToErrorStream;
	}
}
