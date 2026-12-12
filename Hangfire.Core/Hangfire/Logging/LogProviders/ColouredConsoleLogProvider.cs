using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Hangfire.Logging.LogProviders
{
	// Token: 0x02000124 RID: 292
	public class ColouredConsoleLogProvider : ILogProvider
	{
		// Token: 0x0600077E RID: 1918 RVA: 0x00018714 File Offset: 0x00016914
		public ILog GetLogger(string name)
		{
			return new ColouredConsoleLogProvider.ColouredConsoleLogger(name);
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x0001871C File Offset: 0x0001691C
		// (set) Token: 0x06000780 RID: 1920 RVA: 0x00018724 File Offset: 0x00016924
		public static Dictionary<LogLevel, ConsoleColor> Colors { get; set; } = new Dictionary<LogLevel, ConsoleColor>
		{
			{
				LogLevel.Fatal,
				ConsoleColor.Red
			},
			{
				LogLevel.Error,
				ConsoleColor.Yellow
			},
			{
				LogLevel.Warn,
				ConsoleColor.Magenta
			},
			{
				LogLevel.Info,
				ConsoleColor.White
			},
			{
				LogLevel.Debug,
				ConsoleColor.Gray
			},
			{
				LogLevel.Trace,
				ConsoleColor.DarkGray
			}
		};

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000781 RID: 1921 RVA: 0x0001872C File Offset: 0x0001692C
		// (set) Token: 0x06000782 RID: 1922 RVA: 0x00018734 File Offset: 0x00016934
		public static ColouredConsoleLogProvider.MessageFormatterDelegate MessageFormatter { get; set; } = new ColouredConsoleLogProvider.MessageFormatterDelegate(ColouredConsoleLogProvider.DefaultMessageFormatter);

		// Token: 0x06000783 RID: 1923 RVA: 0x0001873C File Offset: 0x0001693C
		protected static string DefaultMessageFormatter(string loggerName, LogLevel level, object message, Exception e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss", CultureInfo.InvariantCulture));
			stringBuilder.Append(" ");
			stringBuilder.Append(("[" + level.ToString().ToUpper() + "]").PadRight(8));
			stringBuilder.Append("(" + loggerName + ") ");
			stringBuilder.Append(message);
			if (e != null)
			{
				stringBuilder.Append(Environment.NewLine).Append(e.GetType());
				stringBuilder.Append(Environment.NewLine).Append(e.Message);
				stringBuilder.Append(Environment.NewLine).Append(e.StackTrace);
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// A delegate returning a formatted log message
		/// </summary>
		/// <param name="loggerName">The name of the Logger</param>
		/// <param name="level">The Log Level</param>
		/// <param name="message">The Log Message</param>
		/// <param name="e">The Exception, if there is one</param>
		/// <returns>A formatted Log Message string.</returns>
		// Token: 0x020001E8 RID: 488
		// (Invoke) Token: 0x06000C89 RID: 3209
		public delegate string MessageFormatterDelegate(string loggerName, LogLevel level, object message, Exception e);

		// Token: 0x020001E9 RID: 489
		internal class ColouredConsoleLogger : ILog
		{
			// Token: 0x06000C8C RID: 3212 RVA: 0x00028288 File Offset: 0x00026488
			public ColouredConsoleLogger(string name)
			{
				this._name = name;
			}

			// Token: 0x06000C8D RID: 3213 RVA: 0x00028298 File Offset: 0x00026498
			public bool Log(LogLevel logLevel, Func<string> messageFunc, Exception exception)
			{
				if (messageFunc == null)
				{
					return true;
				}
				this.Write(logLevel, messageFunc(), exception);
				return true;
			}

			// Token: 0x06000C8E RID: 3214 RVA: 0x000282B4 File Offset: 0x000264B4
			protected void Write(LogLevel logLevel, string message, Exception e = null)
			{
				string text = ColouredConsoleLogProvider.MessageFormatter(this._name, logLevel, message, e);
				ConsoleColor consoleColor;
				if (ColouredConsoleLogProvider.Colors.TryGetValue(logLevel, out consoleColor))
				{
					object @lock = ColouredConsoleLogProvider.ColouredConsoleLogger.Lock;
					lock (@lock)
					{
						ConsoleColor foregroundColor = Console.ForegroundColor;
						try
						{
							Console.ForegroundColor = consoleColor;
							Console.Out.WriteLine(text);
							return;
						}
						finally
						{
							Console.ForegroundColor = foregroundColor;
						}
					}
				}
				Console.Out.WriteLine(text);
			}

			// Token: 0x0400042B RID: 1067
			private static readonly object Lock = new object();

			// Token: 0x0400042C RID: 1068
			private readonly string _name;
		}
	}
}
