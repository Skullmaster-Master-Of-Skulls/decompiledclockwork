using System;

namespace NLog.Targets
{
	/// <summary>
	/// Mock target - useful for testing.
	/// </summary>
	/// <seealso href="https://github.com/nlog/nlog/wiki/Debug-target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/Debug/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/Debug/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000157 RID: 343
	[Target("Debug")]
	public sealed class DebugTarget : TargetWithLayout
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.DebugTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x06000C74 RID: 3188 RVA: 0x0001CEE2 File Offset: 0x0001B0E2
		public DebugTarget()
		{
			this.LastMessage = string.Empty;
			this.Counter = 0;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.DebugTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		/// <param name="name">Name of the target.</param>
		// Token: 0x06000C75 RID: 3189 RVA: 0x0001CEFC File Offset: 0x0001B0FC
		public DebugTarget(string name)
			: this()
		{
			base.Name = name;
		}

		/// <summary>
		/// Gets the number of times this target has been called.
		/// </summary>
		/// <docgen category="Debugging Options" order="10" />
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000C76 RID: 3190 RVA: 0x0001CF0B File Offset: 0x0001B10B
		// (set) Token: 0x06000C77 RID: 3191 RVA: 0x0001CF13 File Offset: 0x0001B113
		public int Counter { get; private set; }

		/// <summary>
		/// Gets the last message rendered by this target.
		/// </summary>
		/// <docgen category="Debugging Options" order="10" />
		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000C78 RID: 3192 RVA: 0x0001CF1C File Offset: 0x0001B11C
		// (set) Token: 0x06000C79 RID: 3193 RVA: 0x0001CF24 File Offset: 0x0001B124
		public string LastMessage { get; private set; }

		/// <summary>
		/// Increases the number of messages.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x06000C7A RID: 3194 RVA: 0x0001CF2D File Offset: 0x0001B12D
		protected override void Write(LogEventInfo logEvent)
		{
			this.Counter++;
			this.LastMessage = this.Layout.Render(logEvent);
		}
	}
}
