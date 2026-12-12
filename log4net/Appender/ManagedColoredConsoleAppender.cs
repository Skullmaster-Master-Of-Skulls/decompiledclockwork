using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	/// <summary>
	/// Appends colorful logging events to the console, using the .NET 2
	/// built-in capabilities.
	/// </summary>
	/// <remarks>
	/// <para>
	/// ManagedColoredConsoleAppender appends log events to the standard output stream
	/// or the error output stream using a layout specified by the 
	/// user. It also allows the color of a specific type of message to be set.
	/// </para>
	/// <para>
	/// By default, all output is written to the console's standard output stream.
	/// The <see cref="P:log4net.Appender.ManagedColoredConsoleAppender.Target" /> property can be set to direct the output to the
	/// error stream.
	/// </para>
	/// <para>
	/// When configuring the colored console appender, mappings should be
	/// specified to map logging levels to colors. For example:
	/// </para>
	/// <code lang="XML" escaped="true">
	/// <mapping>
	/// 	<level value="ERROR" />
	/// 	<foreColor value="DarkRed" />
	/// 	<backColor value="White" />
	/// </mapping>
	/// <mapping>
	/// 	<level value="WARN" />
	/// 	<foreColor value="Yellow" />
	/// </mapping>
	/// <mapping>
	/// 	<level value="INFO" />
	/// 	<foreColor value="White" />
	/// </mapping>
	/// <mapping>
	/// 	<level value="DEBUG" />
	/// 	<foreColor value="Blue" />
	/// </mapping>
	/// </code>
	/// <para>
	/// The Level is the standard log4net logging level while
	/// ForeColor and BackColor are the values of <see cref="T:System.ConsoleColor" />
	/// enumeration.
	/// </para>
	/// <para>
	/// Based on the ColoredConsoleAppender
	/// </para>
	/// </remarks>
	/// <author>Rick Hobbs</author>
	/// <author>Nicko Cadell</author>
	/// <author>Pavlos Touboulidis</author>
	// Token: 0x0200002F RID: 47
	public class ManagedColoredConsoleAppender : AppenderSkeleton
	{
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
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00005E7B File Offset: 0x0000407B
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x00005E90 File Offset: 0x00004090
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
		/// Add a mapping of level to color - done by the config file
		/// </summary>
		/// <param name="mapping">The mapping to add</param>
		/// <remarks>
		/// <para>
		/// Add a <see cref="T:log4net.Appender.ManagedColoredConsoleAppender.LevelColors" /> mapping to this appender.
		/// Each mapping defines the foreground and background colors
		/// for a level.
		/// </para>
		/// </remarks>
		// Token: 0x060001B1 RID: 433 RVA: 0x00005EC0 File Offset: 0x000040C0
		public void AddMapping(ManagedColoredConsoleAppender.LevelColors mapping)
		{
			this.m_levelMapping.Add(mapping);
		}

		/// <summary>
		/// This method is called by the <see cref="M:AppenderSkeleton.DoAppend(log4net.Core.LoggingEvent)" /> method.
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
		// Token: 0x060001B2 RID: 434 RVA: 0x00005ED0 File Offset: 0x000040D0
		protected override void Append(LoggingEvent loggingEvent)
		{
			TextWriter textWriter;
			if (this.m_writeToErrorStream)
			{
				textWriter = Console.Error;
			}
			else
			{
				textWriter = Console.Out;
			}
			Console.ResetColor();
			ManagedColoredConsoleAppender.LevelColors levelColors = this.m_levelMapping.Lookup(loggingEvent.Level) as ManagedColoredConsoleAppender.LevelColors;
			if (levelColors != null)
			{
				if (levelColors.HasBackColor)
				{
					Console.BackgroundColor = levelColors.BackColor;
				}
				if (levelColors.HasForeColor)
				{
					Console.ForegroundColor = levelColors.ForeColor;
				}
			}
			string text = base.RenderLoggingEvent(loggingEvent);
			textWriter.Write(text);
			Console.ResetColor();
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
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x00005F4C File Offset: 0x0000414C
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Initialize the options for this appender
		/// </summary>
		/// <remarks>
		/// <para>
		/// Initialize the level to color mappings set on this appender.
		/// </para>
		/// </remarks>
		// Token: 0x060001B4 RID: 436 RVA: 0x00005F4F File Offset: 0x0000414F
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			this.m_levelMapping.ActivateOptions();
		}

		/// <summary>
		/// The <see cref="P:log4net.Appender.ManagedColoredConsoleAppender.Target" /> to use when writing to the Console 
		/// standard output stream.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <see cref="P:log4net.Appender.ManagedColoredConsoleAppender.Target" /> to use when writing to the Console 
		/// standard output stream.
		/// </para>
		/// </remarks>
		// Token: 0x040000BF RID: 191
		public const string ConsoleOut = "Console.Out";

		/// <summary>
		/// The <see cref="P:log4net.Appender.ManagedColoredConsoleAppender.Target" /> to use when writing to the Console 
		/// standard error output stream.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <see cref="P:log4net.Appender.ManagedColoredConsoleAppender.Target" /> to use when writing to the Console 
		/// standard error output stream.
		/// </para>
		/// </remarks>
		// Token: 0x040000C0 RID: 192
		public const string ConsoleError = "Console.Error";

		/// <summary>
		/// Flag to write output to the error stream rather than the standard output stream
		/// </summary>
		// Token: 0x040000C1 RID: 193
		private bool m_writeToErrorStream;

		/// <summary>
		/// Mapping from level object to color value
		/// </summary>
		// Token: 0x040000C2 RID: 194
		private LevelMapping m_levelMapping = new LevelMapping();

		/// <summary>
		/// A class to act as a mapping between the level that a logging call is made at and
		/// the color it should be displayed as.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Defines the mapping between a level and the color it should be displayed in.
		/// </para>
		/// </remarks>
		// Token: 0x02000030 RID: 48
		public class LevelColors : LevelMappingEntry
		{
			/// <summary>
			/// The mapped foreground color for the specified level
			/// </summary>
			/// <remarks>
			/// <para>
			/// Required property.
			/// The mapped foreground color for the specified level.
			/// </para>
			/// </remarks>
			// Token: 0x17000064 RID: 100
			// (get) Token: 0x060001B5 RID: 437 RVA: 0x00005F62 File Offset: 0x00004162
			// (set) Token: 0x060001B6 RID: 438 RVA: 0x00005F6A File Offset: 0x0000416A
			public ConsoleColor ForeColor
			{
				get
				{
					return this.foreColor;
				}
				set
				{
					this.foreColor = value;
					this.hasForeColor = true;
				}
			}

			// Token: 0x17000065 RID: 101
			// (get) Token: 0x060001B7 RID: 439 RVA: 0x00005F7A File Offset: 0x0000417A
			internal bool HasForeColor
			{
				get
				{
					return this.hasForeColor;
				}
			}

			/// <summary>
			/// The mapped background color for the specified level
			/// </summary>
			/// <remarks>
			/// <para>
			/// Required property.
			/// The mapped background color for the specified level.
			/// </para>
			/// </remarks>
			// Token: 0x17000066 RID: 102
			// (get) Token: 0x060001B8 RID: 440 RVA: 0x00005F82 File Offset: 0x00004182
			// (set) Token: 0x060001B9 RID: 441 RVA: 0x00005F8A File Offset: 0x0000418A
			public ConsoleColor BackColor
			{
				get
				{
					return this.backColor;
				}
				set
				{
					this.backColor = value;
					this.hasBackColor = true;
				}
			}

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x060001BA RID: 442 RVA: 0x00005F9A File Offset: 0x0000419A
			internal bool HasBackColor
			{
				get
				{
					return this.hasBackColor;
				}
			}

			// Token: 0x040000C3 RID: 195
			private ConsoleColor foreColor;

			// Token: 0x040000C4 RID: 196
			private bool hasForeColor;

			// Token: 0x040000C5 RID: 197
			private ConsoleColor backColor;

			// Token: 0x040000C6 RID: 198
			private bool hasBackColor;
		}
	}
}
