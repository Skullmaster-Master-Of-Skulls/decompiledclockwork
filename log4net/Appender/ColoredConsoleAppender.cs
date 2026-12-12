using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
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
	/// ColoredConsoleAppender appends log events to the standard output stream
	/// or the error output stream using a layout specified by the 
	/// user. It also allows the color of a specific type of message to be set.
	/// </para>
	/// <para>
	/// By default, all output is written to the console's standard output stream.
	/// The <see cref="P:log4net.Appender.ColoredConsoleAppender.Target" /> property can be set to direct the output to the
	/// error stream.
	/// </para>
	/// <para>
	/// NOTE: This appender writes directly to the application's attached console
	/// not to the <c>System.Console.Out</c> or <c>System.Console.Error</c> <c>TextWriter</c>.
	/// The <c>System.Console.Out</c> and <c>System.Console.Error</c> streams can be
	/// programmatically redirected (for example NUnit does this to capture program output).
	/// This appender will ignore these redirections because it needs to use Win32
	/// API calls to colorize the output. To respect these redirections the <see cref="T:log4net.Appender.ConsoleAppender" />
	/// must be used.
	/// </para>
	/// <para>
	/// When configuring the colored console appender, mapping should be
	/// specified to map a logging level to a color. For example:
	/// </para>
	/// <code lang="XML" escaped="true">
	/// <mapping>
	/// 	<level value="ERROR" />
	/// 	<foreColor value="White" />
	/// 	<backColor value="Red, HighIntensity" />
	/// </mapping>
	/// <mapping>
	/// 	<level value="DEBUG" />
	/// 	<backColor value="Green" />
	/// </mapping>
	/// </code>
	/// <para>
	/// The Level is the standard log4net logging level and ForeColor and BackColor can be any
	/// combination of the following values:
	/// <list type="bullet">
	/// <item><term>Blue</term><description></description></item>
	/// <item><term>Green</term><description></description></item>
	/// <item><term>Red</term><description></description></item>
	/// <item><term>White</term><description></description></item>
	/// <item><term>Yellow</term><description></description></item>
	/// <item><term>Purple</term><description></description></item>
	/// <item><term>Cyan</term><description></description></item>
	/// <item><term>HighIntensity</term><description></description></item>
	/// </list>
	/// </para>
	/// </remarks>
	/// <author>Rick Hobbs</author>
	/// <author>Nicko Cadell</author>
	// Token: 0x02000017 RID: 23
	public class ColoredConsoleAppender : AppenderSkeleton
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Appender.ColoredConsoleAppender" /> class.
		/// </summary>
		/// <remarks>
		/// The instance of the <see cref="T:log4net.Appender.ColoredConsoleAppender" /> class is set up to write 
		/// to the standard output stream.
		/// </remarks>
		// Token: 0x060000E1 RID: 225 RVA: 0x00004090 File Offset: 0x00002290
		public ColoredConsoleAppender()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Appender.ColoredConsoleAppender" /> class
		/// with the specified layout.
		/// </summary>
		/// <param name="layout">the layout to use for this appender</param>
		/// <remarks>
		/// The instance of the <see cref="T:log4net.Appender.ColoredConsoleAppender" /> class is set up to write 
		/// to the standard output stream.
		/// </remarks>
		// Token: 0x060000E2 RID: 226 RVA: 0x000040A3 File Offset: 0x000022A3
		[Obsolete("Instead use the default constructor and set the Layout property")]
		public ColoredConsoleAppender(ILayout layout)
			: this(layout, false)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Appender.ColoredConsoleAppender" /> class
		/// with the specified layout.
		/// </summary>
		/// <param name="layout">the layout to use for this appender</param>
		/// <param name="writeToErrorStream">flag set to <c>true</c> to write to the console error stream</param>
		/// <remarks>
		/// When <paramref name="writeToErrorStream" /> is set to <c>true</c>, output is written to
		/// the standard error output stream.  Otherwise, output is written to the standard
		/// output stream.
		/// </remarks>
		// Token: 0x060000E3 RID: 227 RVA: 0x000040AD File Offset: 0x000022AD
		[Obsolete("Instead use the default constructor and set the Layout & Target properties")]
		public ColoredConsoleAppender(ILayout layout, bool writeToErrorStream)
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
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x000040CE File Offset: 0x000022CE
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x000040E4 File Offset: 0x000022E4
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
				if (string.Compare("Console.Error", text, true, CultureInfo.InvariantCulture) == 0)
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
		/// Add a <see cref="T:log4net.Appender.ColoredConsoleAppender.LevelColors" /> mapping to this appender.
		/// Each mapping defines the foreground and background colors
		/// for a level.
		/// </para>
		/// </remarks>
		// Token: 0x060000E6 RID: 230 RVA: 0x0000411A File Offset: 0x0000231A
		public void AddMapping(ColoredConsoleAppender.LevelColors mapping)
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
		// Token: 0x060000E7 RID: 231 RVA: 0x00004128 File Offset: 0x00002328
		[SecuritySafeCritical]
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (this.m_consoleOutputWriter != null)
			{
				IntPtr intPtr = IntPtr.Zero;
				if (this.m_writeToErrorStream)
				{
					intPtr = ColoredConsoleAppender.GetStdHandle(4294967284U);
				}
				else
				{
					intPtr = ColoredConsoleAppender.GetStdHandle(4294967285U);
				}
				ushort num = 7;
				ColoredConsoleAppender.LevelColors levelColors = this.m_levelMapping.Lookup(loggingEvent.Level) as ColoredConsoleAppender.LevelColors;
				if (levelColors != null)
				{
					num = levelColors.CombinedColor;
				}
				string text = base.RenderLoggingEvent(loggingEvent);
				ColoredConsoleAppender.CONSOLE_SCREEN_BUFFER_INFO console_SCREEN_BUFFER_INFO;
				ColoredConsoleAppender.GetConsoleScreenBufferInfo(intPtr, out console_SCREEN_BUFFER_INFO);
				ColoredConsoleAppender.SetConsoleTextAttribute(intPtr, num);
				char[] array = text.ToCharArray();
				int num2 = array.Length;
				bool flag = false;
				if (num2 > 1 && array[num2 - 2] == '\r' && array[num2 - 1] == '\n')
				{
					num2 -= 2;
					flag = true;
				}
				this.m_consoleOutputWriter.Write(array, 0, num2);
				ColoredConsoleAppender.SetConsoleTextAttribute(intPtr, console_SCREEN_BUFFER_INFO.wAttributes);
				if (flag)
				{
					this.m_consoleOutputWriter.Write(ColoredConsoleAppender.s_windowsNewline, 0, 2);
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
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00004205 File Offset: 0x00002405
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
		// Token: 0x060000E9 RID: 233 RVA: 0x00004208 File Offset: 0x00002408
		[SecuritySafeCritical]
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			this.m_levelMapping.ActivateOptions();
			Stream stream;
			if (this.m_writeToErrorStream)
			{
				stream = Console.OpenStandardError();
			}
			else
			{
				stream = Console.OpenStandardOutput();
			}
			Encoding encoding = Encoding.GetEncoding(ColoredConsoleAppender.GetConsoleOutputCP());
			this.m_consoleOutputWriter = new StreamWriter(stream, encoding, 256);
			this.m_consoleOutputWriter.AutoFlush = true;
			GC.SuppressFinalize(this.m_consoleOutputWriter);
		}

		// Token: 0x060000EA RID: 234
		[DllImport("Kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern int GetConsoleOutputCP();

		// Token: 0x060000EB RID: 235
		[DllImport("Kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern bool SetConsoleTextAttribute(IntPtr consoleHandle, ushort attributes);

		// Token: 0x060000EC RID: 236
		[DllImport("Kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern bool GetConsoleScreenBufferInfo(IntPtr consoleHandle, out ColoredConsoleAppender.CONSOLE_SCREEN_BUFFER_INFO bufferInfo);

		// Token: 0x060000ED RID: 237
		[DllImport("Kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern IntPtr GetStdHandle(uint type);

		/// <summary>
		/// The <see cref="P:log4net.Appender.ColoredConsoleAppender.Target" /> to use when writing to the Console 
		/// standard output stream.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <see cref="P:log4net.Appender.ColoredConsoleAppender.Target" /> to use when writing to the Console 
		/// standard output stream.
		/// </para>
		/// </remarks>
		// Token: 0x04000051 RID: 81
		public const string ConsoleOut = "Console.Out";

		/// <summary>
		/// The <see cref="P:log4net.Appender.ColoredConsoleAppender.Target" /> to use when writing to the Console 
		/// standard error output stream.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <see cref="P:log4net.Appender.ColoredConsoleAppender.Target" /> to use when writing to the Console 
		/// standard error output stream.
		/// </para>
		/// </remarks>
		// Token: 0x04000052 RID: 82
		public const string ConsoleError = "Console.Error";

		// Token: 0x04000053 RID: 83
		private const uint STD_OUTPUT_HANDLE = 4294967285U;

		// Token: 0x04000054 RID: 84
		private const uint STD_ERROR_HANDLE = 4294967284U;

		// Token: 0x04000055 RID: 85
		private static readonly char[] s_windowsNewline = new char[] { '\r', '\n' };

		/// <summary>
		/// Flag to write output to the error stream rather than the standard output stream
		/// </summary>
		// Token: 0x04000056 RID: 86
		private bool m_writeToErrorStream;

		/// <summary>
		/// Mapping from level object to color value
		/// </summary>
		// Token: 0x04000057 RID: 87
		private LevelMapping m_levelMapping = new LevelMapping();

		/// <summary>
		/// The console output stream writer to write to
		/// </summary>
		/// <remarks>
		/// <para>
		/// This writer is not thread safe.
		/// </para>
		/// </remarks>
		// Token: 0x04000058 RID: 88
		private StreamWriter m_consoleOutputWriter;

		/// <summary>
		/// The enum of possible color values for use with the color mapping method
		/// </summary>
		/// <remarks>
		/// <para>
		/// The following flags can be combined together to
		/// form the colors.
		/// </para>
		/// </remarks>
		/// <seealso cref="T:log4net.Appender.ColoredConsoleAppender" />
		// Token: 0x02000018 RID: 24
		[Flags]
		public enum Colors
		{
			/// <summary>
			/// color is blue
			/// </summary>
			// Token: 0x0400005A RID: 90
			Blue = 1,
			/// <summary>
			/// color is green
			/// </summary>
			// Token: 0x0400005B RID: 91
			Green = 2,
			/// <summary>
			/// color is red
			/// </summary>
			// Token: 0x0400005C RID: 92
			Red = 4,
			/// <summary>
			/// color is white
			/// </summary>
			// Token: 0x0400005D RID: 93
			White = 7,
			/// <summary>
			/// color is yellow
			/// </summary>
			// Token: 0x0400005E RID: 94
			Yellow = 6,
			/// <summary>
			/// color is purple
			/// </summary>
			// Token: 0x0400005F RID: 95
			Purple = 5,
			/// <summary>
			/// color is cyan
			/// </summary>
			// Token: 0x04000060 RID: 96
			Cyan = 3,
			/// <summary>
			/// color is intensified
			/// </summary>
			// Token: 0x04000061 RID: 97
			HighIntensity = 8
		}

		// Token: 0x02000019 RID: 25
		private struct COORD
		{
			// Token: 0x04000062 RID: 98
			public ushort x;

			// Token: 0x04000063 RID: 99
			public ushort y;
		}

		// Token: 0x0200001A RID: 26
		private struct SMALL_RECT
		{
			// Token: 0x04000064 RID: 100
			public ushort Left;

			// Token: 0x04000065 RID: 101
			public ushort Top;

			// Token: 0x04000066 RID: 102
			public ushort Right;

			// Token: 0x04000067 RID: 103
			public ushort Bottom;
		}

		// Token: 0x0200001B RID: 27
		private struct CONSOLE_SCREEN_BUFFER_INFO
		{
			// Token: 0x04000068 RID: 104
			public ColoredConsoleAppender.COORD dwSize;

			// Token: 0x04000069 RID: 105
			public ColoredConsoleAppender.COORD dwCursorPosition;

			// Token: 0x0400006A RID: 106
			public ushort wAttributes;

			// Token: 0x0400006B RID: 107
			public ColoredConsoleAppender.SMALL_RECT srWindow;

			// Token: 0x0400006C RID: 108
			public ColoredConsoleAppender.COORD dwMaximumWindowSize;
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
		// Token: 0x0200001C RID: 28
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
			// Token: 0x1700003D RID: 61
			// (get) Token: 0x060000EF RID: 239 RVA: 0x00004298 File Offset: 0x00002498
			// (set) Token: 0x060000F0 RID: 240 RVA: 0x000042A0 File Offset: 0x000024A0
			public ColoredConsoleAppender.Colors ForeColor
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
			/// The mapped background color for the specified level.
			/// </para>
			/// </remarks>
			// Token: 0x1700003E RID: 62
			// (get) Token: 0x060000F1 RID: 241 RVA: 0x000042A9 File Offset: 0x000024A9
			// (set) Token: 0x060000F2 RID: 242 RVA: 0x000042B1 File Offset: 0x000024B1
			public ColoredConsoleAppender.Colors BackColor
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
			/// Initialize the options for the object
			/// </summary>
			/// <remarks>
			/// <para>
			/// Combine the <see cref="P:log4net.Appender.ColoredConsoleAppender.LevelColors.ForeColor" /> and <see cref="P:log4net.Appender.ColoredConsoleAppender.LevelColors.BackColor" /> together.
			/// </para>
			/// </remarks>
			// Token: 0x060000F3 RID: 243 RVA: 0x000042BA File Offset: 0x000024BA
			public override void ActivateOptions()
			{
				base.ActivateOptions();
				this.m_combinedColor = (ushort)(this.m_foreColor + (int)((int)this.m_backColor << 4));
			}

			/// <summary>
			/// The combined <see cref="P:log4net.Appender.ColoredConsoleAppender.LevelColors.ForeColor" /> and <see cref="P:log4net.Appender.ColoredConsoleAppender.LevelColors.BackColor" /> suitable for 
			/// setting the console color.
			/// </summary>
			// Token: 0x1700003F RID: 63
			// (get) Token: 0x060000F4 RID: 244 RVA: 0x000042D8 File Offset: 0x000024D8
			internal ushort CombinedColor
			{
				get
				{
					return this.m_combinedColor;
				}
			}

			// Token: 0x0400006D RID: 109
			private ColoredConsoleAppender.Colors m_foreColor;

			// Token: 0x0400006E RID: 110
			private ColoredConsoleAppender.Colors m_backColor;

			// Token: 0x0400006F RID: 111
			private ushort m_combinedColor;
		}
	}
}
