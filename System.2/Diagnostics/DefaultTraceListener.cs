using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.Win32;

namespace System.Diagnostics
{
	/// <summary>Provides the default output methods and behavior for tracing.</summary>
	// Token: 0x02000495 RID: 1173
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
	public class DefaultTraceListener : TraceListener
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.DefaultTraceListener" /> class with "Default" as its <see cref="P:System.Diagnostics.TraceListener.Name" /> property value.</summary>
		// Token: 0x06002B78 RID: 11128 RVA: 0x000C4D65 File Offset: 0x000C2F65
		public DefaultTraceListener()
			: base("Default")
		{
		}

		/// <summary>Gets or sets a value indicating whether the application is running in user-interface mode.</summary>
		/// <returns>
		///   <see langword="true" /> if user-interface mode is enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x06002B79 RID: 11129 RVA: 0x000C4D72 File Offset: 0x000C2F72
		// (set) Token: 0x06002B7A RID: 11130 RVA: 0x000C4D88 File Offset: 0x000C2F88
		public bool AssertUiEnabled
		{
			get
			{
				if (!this.settingsInitialized)
				{
					this.InitializeSettings();
				}
				return this.assertUIEnabled;
			}
			set
			{
				if (!this.settingsInitialized)
				{
					this.InitializeSettings();
				}
				this.assertUIEnabled = value;
			}
		}

		/// <summary>Gets or sets the name of a log file to write trace or debug messages to.</summary>
		/// <returns>The name of a log file to write trace or debug messages to.</returns>
		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06002B7B RID: 11131 RVA: 0x000C4D9F File Offset: 0x000C2F9F
		// (set) Token: 0x06002B7C RID: 11132 RVA: 0x000C4DB5 File Offset: 0x000C2FB5
		public string LogFileName
		{
			get
			{
				if (!this.settingsInitialized)
				{
					this.InitializeSettings();
				}
				return this.logFileName;
			}
			set
			{
				if (!this.settingsInitialized)
				{
					this.InitializeSettings();
				}
				this.logFileName = value;
			}
		}

		/// <summary>Emits or displays a message and a stack trace for an assertion that always fails.</summary>
		/// <param name="message">The message to emit or display.</param>
		// Token: 0x06002B7D RID: 11133 RVA: 0x000C4DCC File Offset: 0x000C2FCC
		public override void Fail(string message)
		{
			this.Fail(message, null);
		}

		/// <summary>Emits or displays detailed messages and a stack trace for an assertion that always fails.</summary>
		/// <param name="message">The message to emit or display.</param>
		/// <param name="detailMessage">The detailed message to emit or display.</param>
		// Token: 0x06002B7E RID: 11134 RVA: 0x000C4DD8 File Offset: 0x000C2FD8
		public override void Fail(string message, string detailMessage)
		{
			StackTrace stackTrace = new StackTrace(true);
			int num = 0;
			bool uiPermission = DefaultTraceListener.UiPermission;
			string text;
			try
			{
				text = stackTrace.ToString();
			}
			catch
			{
				text = "";
			}
			this.WriteAssert(text, message, detailMessage);
			if (this.AssertUiEnabled && uiPermission)
			{
				AssertWrapper.ShowAssert(text, stackTrace.GetFrame(num), message, detailMessage);
			}
		}

		// Token: 0x06002B7F RID: 11135 RVA: 0x000C4E38 File Offset: 0x000C3038
		private void InitializeSettings()
		{
			this.assertUIEnabled = DiagnosticsConfiguration.AssertUIEnabled;
			this.logFileName = DiagnosticsConfiguration.LogFileName;
			this.settingsInitialized = true;
		}

		// Token: 0x06002B80 RID: 11136 RVA: 0x000C4E58 File Offset: 0x000C3058
		private void WriteAssert(string stackTrace, string message, string detailMessage)
		{
			string text = string.Concat(new string[]
			{
				SR.GetString("DebugAssertBanner"),
				Environment.NewLine,
				SR.GetString("DebugAssertShortMessage"),
				Environment.NewLine,
				message,
				Environment.NewLine,
				SR.GetString("DebugAssertLongMessage"),
				Environment.NewLine,
				detailMessage,
				Environment.NewLine,
				stackTrace
			});
			this.WriteLine(text);
		}

		// Token: 0x06002B81 RID: 11137 RVA: 0x000C4ED8 File Offset: 0x000C30D8
		private void WriteToLogFile(string message, bool useWriteLine)
		{
			try
			{
				FileInfo fileInfo = new FileInfo(this.LogFileName);
				using (Stream stream = fileInfo.Open(FileMode.OpenOrCreate))
				{
					using (StreamWriter streamWriter = new StreamWriter(stream))
					{
						stream.Position = stream.Length;
						if (useWriteLine)
						{
							streamWriter.WriteLine(message);
						}
						else
						{
							streamWriter.Write(message);
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.WriteLine(SR.GetString("ExceptionOccurred", new object[]
				{
					this.LogFileName,
					ex.ToString()
				}), false);
			}
		}

		/// <summary>Writes the output to the <see langword="OutputDebugString" /> function and to the <see cref="M:System.Diagnostics.Debugger.Log(System.Int32,System.String,System.String)" /> method.</summary>
		/// <param name="message">The message to write to <see langword="OutputDebugString" /> and <see cref="M:System.Diagnostics.Debugger.Log(System.Int32,System.String,System.String)" />.</param>
		// Token: 0x06002B82 RID: 11138 RVA: 0x000C4F90 File Offset: 0x000C3190
		public override void Write(string message)
		{
			this.Write(message, true);
		}

		// Token: 0x06002B83 RID: 11139 RVA: 0x000C4F9C File Offset: 0x000C319C
		private void Write(string message, bool useLogFile)
		{
			if (base.NeedIndent)
			{
				this.WriteIndent();
			}
			if (message == null || message.Length <= 16384)
			{
				this.internalWrite(message);
			}
			else
			{
				int i;
				for (i = 0; i < message.Length - 16384; i += 16384)
				{
					this.internalWrite(message.Substring(i, 16384));
				}
				this.internalWrite(message.Substring(i));
			}
			if (useLogFile && this.LogFileName.Length != 0)
			{
				this.WriteToLogFile(message, false);
			}
		}

		// Token: 0x06002B84 RID: 11140 RVA: 0x000C5022 File Offset: 0x000C3222
		private void internalWrite(string message)
		{
			if (Debugger.IsLogging())
			{
				Debugger.Log(0, null, message);
				return;
			}
			if (message == null)
			{
				SafeNativeMethods.OutputDebugString(string.Empty);
				return;
			}
			SafeNativeMethods.OutputDebugString(message);
		}

		/// <summary>Writes the output to the <see langword="OutputDebugString" /> function and to the <see cref="M:System.Diagnostics.Debugger.Log(System.Int32,System.String,System.String)" /> method, followed by a carriage return and line feed (\r\n).</summary>
		/// <param name="message">The message to write to <see langword="OutputDebugString" /> and <see cref="M:System.Diagnostics.Debugger.Log(System.Int32,System.String,System.String)" />.</param>
		// Token: 0x06002B85 RID: 11141 RVA: 0x000C5048 File Offset: 0x000C3248
		public override void WriteLine(string message)
		{
			this.WriteLine(message, true);
		}

		// Token: 0x06002B86 RID: 11142 RVA: 0x000C5052 File Offset: 0x000C3252
		private void WriteLine(string message, bool useLogFile)
		{
			if (base.NeedIndent)
			{
				this.WriteIndent();
			}
			this.Write(message + Environment.NewLine, useLogFile);
			base.NeedIndent = true;
		}

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06002B87 RID: 11143 RVA: 0x000C507C File Offset: 0x000C327C
		private static bool UiPermission
		{
			get
			{
				bool flag = false;
				try
				{
					new UIPermission(UIPermissionWindow.SafeSubWindows).Demand();
					flag = true;
				}
				catch
				{
				}
				return flag;
			}
		}

		// Token: 0x0400266C RID: 9836
		private bool assertUIEnabled;

		// Token: 0x0400266D RID: 9837
		private string logFileName;

		// Token: 0x0400266E RID: 9838
		private bool settingsInitialized;

		// Token: 0x0400266F RID: 9839
		private const int internalWriteSize = 16384;
	}
}
