using System;
using System.Text;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	/// <summary>
	/// Appends logging events to the terminal using ANSI color escape sequences.
	/// </summary>
	/// <remarks>
	/// <para>
	/// AnsiColorTerminalAppender appends log events to the standard output stream
	/// or the error output stream using a layout specified by the 
	/// user. It also allows the color of a specific level of message to be set.
	/// </para>
	/// <note>
	/// This appender expects the terminal to understand the VT100 control set 
	/// in order to interpret the color codes. If the terminal or console does not
	/// understand the control codes the behavior is not defined.
	/// </note>
	/// <para>
	/// By default, all output is written to the console's standard output stream.
	/// The <see cref="P:log4net.Appender.AnsiColorTerminalAppender.Target" /> property can be set to direct the output to the
	/// error stream.
	/// </para>
	/// <para>
	/// NOTE: This appender writes each message to the <c>System.Console.Out</c> or 
	/// <c>System.Console.Error</c> that is set at the time the event is appended.
	/// Therefore it is possible to programmatically redirect the output of this appender 
	/// (for example NUnit does this to capture program output). While this is the desired
	/// behavior of this appender it may have security implications in your application. 
	/// </para>
	/// <para>
	/// When configuring the ANSI colored terminal appender, a mapping should be
	/// specified to map a logging level to a color. For example:
	/// </para>
	/// <code lang="XML" escaped="true">
	/// <mapping>
	/// 	<level value="ERROR" />
	/// 	<foreColor value="White" />
	/// 	<backColor value="Red" />
	///     <attributes value="Bright,Underscore" />
	/// </mapping>
	/// <mapping>
	/// 	<level value="DEBUG" />
	/// 	<backColor value="Green" />
	/// </mapping>
	/// </code>
	/// <para>
	/// The Level is the standard log4net logging level and ForeColor and BackColor can be any
	/// of the following values:
	/// <list type="bullet">
	/// <item><term>Blue</term><description></description></item>
	/// <item><term>Green</term><description></description></item>
	/// <item><term>Red</term><description></description></item>
	/// <item><term>White</term><description></description></item>
	/// <item><term>Yellow</term><description></description></item>
	/// <item><term>Purple</term><description></description></item>
	/// <item><term>Cyan</term><description></description></item>
	/// </list>
	/// These color values cannot be combined together to make new colors.
	/// </para>
	/// <para>
	/// The attributes can be any combination of the following:
	/// <list type="bullet">
	/// <item><term>Bright</term><description>foreground is brighter</description></item>
	/// <item><term>Dim</term><description>foreground is dimmer</description></item>
	/// <item><term>Underscore</term><description>message is underlined</description></item>
	/// <item><term>Blink</term><description>foreground is blinking (does not work on all terminals)</description></item>
	/// <item><term>Reverse</term><description>foreground and background are reversed</description></item>
	/// <item><term>Hidden</term><description>output is hidden</description></item>
	/// <item><term>Strikethrough</term><description>message has a line through it</description></item>
	/// </list>
	/// While any of these attributes may be combined together not all combinations
	/// work well together, for example setting both <i>Bright</i> and <i>Dim</i> attributes makes
	/// no sense.
	/// </para>
	/// </remarks>
	/// <author>Patrick Wagstrom</author>
	/// <author>Nicko Cadell</author>
	// Token: 0x0200000A RID: 10
	public class AnsiColorTerminalAppender : AppenderSkeleton
	{
		/// <summary>
		/// Target is the value of the console output stream.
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
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600006B RID: 107 RVA: 0x000031C0 File Offset: 0x000013C0
		// (set) Token: 0x0600006C RID: 108 RVA: 0x000031D8 File Offset: 0x000013D8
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
		/// Add a mapping of level to color
		/// </summary>
		/// <param name="mapping">The mapping to add</param>
		/// <remarks>
		/// <para>
		/// Add a <see cref="T:log4net.Appender.AnsiColorTerminalAppender.LevelColors" /> mapping to this appender.
		/// Each mapping defines the foreground and background colours
		/// for a level.
		/// </para>
		/// </remarks>
		// Token: 0x0600006D RID: 109 RVA: 0x00003208 File Offset: 0x00001408
		public void AddMapping(AnsiColorTerminalAppender.LevelColors mapping)
		{
			this.m_levelMapping.Add(mapping);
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
		// Token: 0x0600006E RID: 110 RVA: 0x00003218 File Offset: 0x00001418
		protected override void Append(LoggingEvent loggingEvent)
		{
			string text = base.RenderLoggingEvent(loggingEvent);
			AnsiColorTerminalAppender.LevelColors levelColors = this.m_levelMapping.Lookup(loggingEvent.Level) as AnsiColorTerminalAppender.LevelColors;
			if (levelColors != null)
			{
				text = levelColors.CombinedColor + text;
			}
			if (text.Length > 1)
			{
				if (text.EndsWith("\r\n") || text.EndsWith("\n\r"))
				{
					text = text.Insert(text.Length - 2, "\u001b[0m");
				}
				else if (text.EndsWith("\n") || text.EndsWith("\r"))
				{
					text = text.Insert(text.Length - 1, "\u001b[0m");
				}
				else
				{
					text += "\u001b[0m";
				}
			}
			else if (text[0] == '\n' || text[0] == '\r')
			{
				text = "\u001b[0m" + text;
			}
			else
			{
				text += "\u001b[0m";
			}
			if (this.m_writeToErrorStream)
			{
				Console.Error.Write(text);
				return;
			}
			Console.Write(text);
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
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00003315 File Offset: 0x00001515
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
		// Token: 0x06000070 RID: 112 RVA: 0x00003318 File Offset: 0x00001518
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			this.m_levelMapping.ActivateOptions();
		}

		/// <summary>
		/// The <see cref="P:log4net.Appender.AnsiColorTerminalAppender.Target" /> to use when writing to the Console 
		/// standard output stream.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <see cref="P:log4net.Appender.AnsiColorTerminalAppender.Target" /> to use when writing to the Console 
		/// standard output stream.
		/// </para>
		/// </remarks>
		// Token: 0x04000028 RID: 40
		public const string ConsoleOut = "Console.Out";

		/// <summary>
		/// The <see cref="P:log4net.Appender.AnsiColorTerminalAppender.Target" /> to use when writing to the Console 
		/// standard error output stream.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <see cref="P:log4net.Appender.AnsiColorTerminalAppender.Target" /> to use when writing to the Console 
		/// standard error output stream.
		/// </para>
		/// </remarks>
		// Token: 0x04000029 RID: 41
		public const string ConsoleError = "Console.Error";

		/// <summary>
		/// Ansi code to reset terminal
		/// </summary>
		// Token: 0x0400002A RID: 42
		private const string PostEventCodes = "\u001b[0m";

		/// <summary>
		/// Flag to write output to the error stream rather than the standard output stream
		/// </summary>
		// Token: 0x0400002B RID: 43
		private bool m_writeToErrorStream;

		/// <summary>
		/// Mapping from level object to color value
		/// </summary>
		// Token: 0x0400002C RID: 44
		private LevelMapping m_levelMapping = new LevelMapping();

		/// <summary>
		/// The enum of possible display attributes
		/// </summary>
		/// <remarks>
		/// <para>
		/// The following flags can be combined together to
		/// form the ANSI color attributes.
		/// </para>
		/// </remarks>
		/// <seealso cref="T:log4net.Appender.AnsiColorTerminalAppender" />
		// Token: 0x0200000B RID: 11
		[Flags]
		public enum AnsiAttributes
		{
			/// <summary>
			/// text is bright
			/// </summary>
			// Token: 0x0400002E RID: 46
			Bright = 1,
			/// <summary>
			/// text is dim
			/// </summary>
			// Token: 0x0400002F RID: 47
			Dim = 2,
			/// <summary>
			/// text is underlined
			/// </summary>
			// Token: 0x04000030 RID: 48
			Underscore = 4,
			/// <summary>
			/// text is blinking
			/// </summary>
			/// <remarks>
			/// Not all terminals support this attribute
			/// </remarks>
			// Token: 0x04000031 RID: 49
			Blink = 8,
			/// <summary>
			/// text and background colors are reversed
			/// </summary>
			// Token: 0x04000032 RID: 50
			Reverse = 16,
			/// <summary>
			/// text is hidden
			/// </summary>
			// Token: 0x04000033 RID: 51
			Hidden = 32,
			/// <summary>
			/// text is displayed with a strikethrough
			/// </summary>
			// Token: 0x04000034 RID: 52
			Strikethrough = 64,
			/// <summary>
			/// text color is light
			/// </summary>
			// Token: 0x04000035 RID: 53
			Light = 128
		}

		/// <summary>
		/// The enum of possible foreground or background color values for 
		/// use with the color mapping method
		/// </summary>
		/// <remarks>
		/// <para>
		/// The output can be in one for the following ANSI colors.
		/// </para>
		/// </remarks>
		/// <seealso cref="T:log4net.Appender.AnsiColorTerminalAppender" />
		// Token: 0x0200000C RID: 12
		public enum AnsiColor
		{
			/// <summary>
			/// color is black
			/// </summary>
			// Token: 0x04000037 RID: 55
			Black,
			/// <summary>
			/// color is red
			/// </summary>
			// Token: 0x04000038 RID: 56
			Red,
			/// <summary>
			/// color is green
			/// </summary>
			// Token: 0x04000039 RID: 57
			Green,
			/// <summary>
			/// color is yellow
			/// </summary>
			// Token: 0x0400003A RID: 58
			Yellow,
			/// <summary>
			/// color is blue
			/// </summary>
			// Token: 0x0400003B RID: 59
			Blue,
			/// <summary>
			/// color is magenta
			/// </summary>
			// Token: 0x0400003C RID: 60
			Magenta,
			/// <summary>
			/// color is cyan
			/// </summary>
			// Token: 0x0400003D RID: 61
			Cyan,
			/// <summary>
			/// color is white
			/// </summary>
			// Token: 0x0400003E RID: 62
			White
		}

		/// <summary>
		/// A class to act as a mapping between the level that a logging call is made at and
		/// the color it should be displayed as.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Defines the mapping between a level and the color it should be displayed in.
		/// </para>
		/// </remarks>
		// Token: 0x0200000E RID: 14
		public class LevelColors : LevelMappingEntry
		{
			/// <summary>
			/// The mapped foreground color for the specified level
			/// </summary>
			/// <remarks>
			/// <para>
			/// Required property.
			/// The mapped foreground color for the specified level
			/// </para>
			/// </remarks>
			// Token: 0x17000021 RID: 33
			// (get) Token: 0x06000075 RID: 117 RVA: 0x00003346 File Offset: 0x00001546
			// (set) Token: 0x06000076 RID: 118 RVA: 0x0000334E File Offset: 0x0000154E
			public AnsiColorTerminalAppender.AnsiColor ForeColor
			{
				get
				{
					return this.m_foreColor;
				}
				set
				{
					this.m_foreColor = value;
				}
			}

			/// <summary>
			/// The mapped background color for the specified level
			/// </summary>
			/// <remarks>
			/// <para>
			/// Required property.
			/// The mapped background color for the specified level
			/// </para>
			/// </remarks>
			// Token: 0x17000022 RID: 34
			// (get) Token: 0x06000077 RID: 119 RVA: 0x00003357 File Offset: 0x00001557
			// (set) Token: 0x06000078 RID: 120 RVA: 0x0000335F File Offset: 0x0000155F
			public AnsiColorTerminalAppender.AnsiColor BackColor
			{
				get
				{
					return this.m_backColor;
				}
				set
				{
					this.m_backColor = value;
				}
			}

			/// <summary>
			/// The color attributes for the specified level
			/// </summary>
			/// <remarks>
			/// <para>
			/// Required property.
			/// The color attributes for the specified level
			/// </para>
			/// </remarks>
			// Token: 0x17000023 RID: 35
			// (get) Token: 0x06000079 RID: 121 RVA: 0x00003368 File Offset: 0x00001568
			// (set) Token: 0x0600007A RID: 122 RVA: 0x00003370 File Offset: 0x00001570
			public AnsiColorTerminalAppender.AnsiAttributes Attributes
			{
				get
				{
					return this.m_attributes;
				}
				set
				{
					this.m_attributes = value;
				}
			}

			/// <summary>
			/// Initialize the options for the object
			/// </summary>
			/// <remarks>
			/// <para>
			/// Combine the <see cref="P:log4net.Appender.AnsiColorTerminalAppender.LevelColors.ForeColor" /> and <see cref="P:log4net.Appender.AnsiColorTerminalAppender.LevelColors.BackColor" /> together
			/// and append the attributes.
			/// </para>
			/// </remarks>
			// Token: 0x0600007B RID: 123 RVA: 0x0000337C File Offset: 0x0000157C
			public override void ActivateOptions()
			{
				base.ActivateOptions();
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("\u001b[0;");
				int num = (((this.m_attributes & AnsiColorTerminalAppender.AnsiAttributes.Light) > (AnsiColorTerminalAppender.AnsiAttributes)0) ? 60 : 0);
				stringBuilder.Append((int)(30 + num + this.m_foreColor));
				stringBuilder.Append(';');
				stringBuilder.Append((int)(40 + num + this.m_backColor));
				if ((this.m_attributes & AnsiColorTerminalAppender.AnsiAttributes.Bright) > (AnsiColorTerminalAppender.AnsiAttributes)0)
				{
					stringBuilder.Append(";1");
				}
				if ((this.m_attributes & AnsiColorTerminalAppender.AnsiAttributes.Dim) > (AnsiColorTerminalAppender.AnsiAttributes)0)
				{
					stringBuilder.Append(";2");
				}
				if ((this.m_attributes & AnsiColorTerminalAppender.AnsiAttributes.Underscore) > (AnsiColorTerminalAppender.AnsiAttributes)0)
				{
					stringBuilder.Append(";4");
				}
				if ((this.m_attributes & AnsiColorTerminalAppender.AnsiAttributes.Blink) > (AnsiColorTerminalAppender.AnsiAttributes)0)
				{
					stringBuilder.Append(";5");
				}
				if ((this.m_attributes & AnsiColorTerminalAppender.AnsiAttributes.Reverse) > (AnsiColorTerminalAppender.AnsiAttributes)0)
				{
					stringBuilder.Append(";7");
				}
				if ((this.m_attributes & AnsiColorTerminalAppender.AnsiAttributes.Hidden) > (AnsiColorTerminalAppender.AnsiAttributes)0)
				{
					stringBuilder.Append(";8");
				}
				if ((this.m_attributes & AnsiColorTerminalAppender.AnsiAttributes.Strikethrough) > (AnsiColorTerminalAppender.AnsiAttributes)0)
				{
					stringBuilder.Append(";9");
				}
				stringBuilder.Append('m');
				this.m_combinedColor = stringBuilder.ToString();
			}

			/// <summary>
			/// The combined <see cref="P:log4net.Appender.AnsiColorTerminalAppender.LevelColors.ForeColor" />, <see cref="P:log4net.Appender.AnsiColorTerminalAppender.LevelColors.BackColor" /> and
			/// <see cref="P:log4net.Appender.AnsiColorTerminalAppender.LevelColors.Attributes" /> suitable for setting the ansi terminal color.
			/// </summary>
			// Token: 0x17000024 RID: 36
			// (get) Token: 0x0600007C RID: 124 RVA: 0x0000349C File Offset: 0x0000169C
			internal string CombinedColor
			{
				get
				{
					return this.m_combinedColor;
				}
			}

			// Token: 0x04000040 RID: 64
			private AnsiColorTerminalAppender.AnsiColor m_foreColor;

			// Token: 0x04000041 RID: 65
			private AnsiColorTerminalAppender.AnsiColor m_backColor;

			// Token: 0x04000042 RID: 66
			private AnsiColorTerminalAppender.AnsiAttributes m_attributes;

			// Token: 0x04000043 RID: 67
			private string m_combinedColor = "";
		}
	}
}
