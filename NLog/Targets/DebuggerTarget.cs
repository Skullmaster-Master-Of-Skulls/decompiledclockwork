using System;
using System.Diagnostics;

namespace NLog.Targets
{
	/// <summary>
	/// Writes log messages to the attached managed debugger.
	/// </summary>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/Debugger/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/Debugger/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000156 RID: 342
	[Target("Debugger")]
	public sealed class DebuggerTarget : TargetWithLayoutHeaderAndFooter
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.DebuggerTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x06000C6F RID: 3183 RVA: 0x0001CE1A File Offset: 0x0001B01A
		public DebuggerTarget()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.DebuggerTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		/// <param name="name">Name of the target.</param>
		// Token: 0x06000C70 RID: 3184 RVA: 0x0001CE22 File Offset: 0x0001B022
		public DebuggerTarget(string name)
			: this()
		{
			base.Name = name;
		}

		/// <summary>
		/// Initializes the target.
		/// </summary>
		// Token: 0x06000C71 RID: 3185 RVA: 0x0001CE31 File Offset: 0x0001B031
		protected override void InitializeTarget()
		{
			base.InitializeTarget();
			if (base.Header != null)
			{
				Debugger.Log(LogLevel.Off.Ordinal, string.Empty, base.Header.Render(LogEventInfo.CreateNullEvent()) + "\n");
			}
		}

		/// <summary>
		/// Closes the target and releases any unmanaged resources.
		/// </summary>
		// Token: 0x06000C72 RID: 3186 RVA: 0x0001CE6F File Offset: 0x0001B06F
		protected override void CloseTarget()
		{
			if (base.Footer != null)
			{
				Debugger.Log(LogLevel.Off.Ordinal, string.Empty, base.Footer.Render(LogEventInfo.CreateNullEvent()) + "\n");
			}
			base.CloseTarget();
		}

		/// <summary>
		/// Writes the specified logging event to the attached debugger.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x06000C73 RID: 3187 RVA: 0x0001CEAD File Offset: 0x0001B0AD
		protected override void Write(LogEventInfo logEvent)
		{
			if (Debugger.IsLogging())
			{
				Debugger.Log(logEvent.Level.Ordinal, logEvent.LoggerName, this.Layout.Render(logEvent) + "\n");
			}
		}
	}
}
