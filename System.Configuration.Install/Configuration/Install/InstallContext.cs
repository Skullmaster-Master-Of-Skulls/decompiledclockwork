using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;

namespace System.Configuration.Install
{
	/// <summary>Contains information about the current installation.</summary>
	// Token: 0x0200000D RID: 13
	public class InstallContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.Install.InstallContext" /> class.</summary>
		// Token: 0x06000043 RID: 67 RVA: 0x000036AF File Offset: 0x000018AF
		public InstallContext()
			: this(null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.Install.InstallContext" /> class, and creates a log file for the installation.</summary>
		/// <param name="logFilePath">The path to the log file for this installation, or <see langword="null" /> if no log file should be created.</param>
		/// <param name="commandLine">The command-line parameters entered when running the installation program, or <see langword="null" /> if none were entered.</param>
		// Token: 0x06000044 RID: 68 RVA: 0x000036B9 File Offset: 0x000018B9
		public InstallContext(string logFilePath, string[] commandLine)
		{
			this.parameters = InstallContext.ParseCommandLine(commandLine);
			if (this.Parameters["logfile"] == null && logFilePath != null)
			{
				this.Parameters["logfile"] = logFilePath;
			}
		}

		/// <summary>Gets the command-line parameters that were entered when InstallUtil.exe was run.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.StringDictionary" /> that represents the command-line parameters that were entered when the installation executable was run.</returns>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000036F3 File Offset: 0x000018F3
		public StringDictionary Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		/// <summary>Determines whether the specified command-line parameter is <see langword="true" />.</summary>
		/// <param name="paramName">The name of the command-line parameter to check.</param>
		/// <returns>
		///   <see langword="true" /> if the specified parameter is set to "yes", "true", "1", or an empty string (""); otherwise, <see langword="false" />.</returns>
		// Token: 0x06000046 RID: 70 RVA: 0x000036FC File Offset: 0x000018FC
		public bool IsParameterTrue(string paramName)
		{
			string text = this.Parameters[paramName.ToLower(CultureInfo.InvariantCulture)];
			return text != null && (string.Compare(text, "true", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text, "yes", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text, "1", StringComparison.OrdinalIgnoreCase) == 0 || "".Equals(text));
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000375C File Offset: 0x0000195C
		internal void LogMessageHelper(string message)
		{
			StreamWriter streamWriter = null;
			try
			{
				if (!string.IsNullOrEmpty(this.Parameters["logfile"]))
				{
					streamWriter = new StreamWriter(this.Parameters["logfile"], true, Encoding.UTF8);
					streamWriter.WriteLine(message);
				}
			}
			finally
			{
				if (streamWriter != null)
				{
					streamWriter.Close();
				}
			}
		}

		/// <summary>Writes a message to the console and to the log file for the installation.</summary>
		/// <param name="message">The message to write.</param>
		// Token: 0x06000048 RID: 72 RVA: 0x000037C4 File Offset: 0x000019C4
		public void LogMessage(string message)
		{
			try
			{
				this.LogMessageHelper(message);
			}
			catch (Exception)
			{
				try
				{
					this.Parameters["logfile"] = Path.Combine(Path.GetTempPath(), Path.GetFileName(this.Parameters["logfile"]));
					this.LogMessageHelper(message);
				}
				catch (Exception)
				{
					this.Parameters["logfile"] = null;
				}
			}
			if (this.IsParameterTrue("LogToConsole") || this.Parameters["logtoconsole"] == null)
			{
				Console.WriteLine(message);
			}
		}

		/// <summary>Parses the command-line parameters into a string dictionary.</summary>
		/// <param name="args">An array containing the command-line parameters.</param>
		/// <returns>A <see cref="T:System.Collections.Specialized.StringDictionary" /> containing the parsed command-line parameters.</returns>
		// Token: 0x06000049 RID: 73 RVA: 0x0000386C File Offset: 0x00001A6C
		protected static StringDictionary ParseCommandLine(string[] args)
		{
			StringDictionary stringDictionary = new StringDictionary();
			if (args == null)
			{
				return stringDictionary;
			}
			for (int i = 0; i < args.Length; i++)
			{
				if (args[i].StartsWith("/", StringComparison.Ordinal) || args[i].StartsWith("-", StringComparison.Ordinal))
				{
					args[i] = args[i].Substring(1);
				}
				int num = args[i].IndexOf('=');
				if (num < 0)
				{
					stringDictionary[args[i].ToLower(CultureInfo.InvariantCulture)] = "";
				}
				else
				{
					stringDictionary[args[i].Substring(0, num).ToLower(CultureInfo.InvariantCulture)] = args[i].Substring(num + 1);
				}
			}
			return stringDictionary;
		}

		// Token: 0x040000B5 RID: 181
		private StringDictionary parameters;
	}
}
